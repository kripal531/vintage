using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using Vintage.Api.Infrastructure;
using Vintage.Application.Abstractions;
using Vintage.Infrastructure.Data;

namespace Vintage.Api.Controllers;

public class LoginDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class ChangePasswordDto
{
    [Required] public string CurrentPassword { get; set; } = "";
    [Required, MinLength(10)] public string NewPassword { get; set; } = "";
}

public class ForgotPasswordDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
}

public class ResetPasswordDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Token { get; set; } = "";
    [Required, MinLength(10)] public string NewPassword { get; set; } = "";
}

[ApiController, Route("api/auth")]
public class AuthController(
    UserManager<ApplicationUser> users, TokenService tokens, IEmailSender email,
    IConfiguration config, ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("login"), EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthTokenDto>> Login(LoginDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);
        if (user is null) return Unauthorized(Problem("Invalid email or password."));
        if (await users.IsLockedOutAsync(user))
            return Unauthorized(Problem("This account is temporarily locked after repeated failed attempts. Please try again later."));
        if (!await users.CheckPasswordAsync(user, dto.Password))
        {
            await users.AccessFailedAsync(user);
            logger.LogWarning("Failed admin login for {UserId}", user.Id);
            return Unauthorized(Problem("Invalid email or password."));
        }
        var roles = await users.GetRolesAsync(user);
        if (!roles.Contains(Roles.Admin) && !roles.Contains(Roles.Editor))
            return Unauthorized(Problem("Invalid email or password."));

        await users.ResetAccessFailedCountAsync(user);
        user.LastLoginAt = DateTime.UtcNow;
        await users.UpdateAsync(user);
        return await tokens.CreateAsync(user);
    }

    [HttpGet("me"), Authorize]
    public async Task<ActionResult<object>> Me()
    {
        var user = await CurrentUserAsync();
        if (user is null) return Unauthorized();
        return new { user.Email, user.DisplayName, Roles = await users.GetRolesAsync(user) };
    }

    /// <summary>Invalidates all tokens for this user by rotating the security stamp.</summary>
    [HttpPost("logout"), Authorize]
    public async Task<IActionResult> Logout()
    {
        var user = await CurrentUserAsync();
        if (user is not null) await users.UpdateSecurityStampAsync(user);
        return NoContent();
    }

    [HttpPost("change-password"), Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        var user = await CurrentUserAsync();
        if (user is null) return Unauthorized();
        var result = await users.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        return result.Succeeded ? NoContent() : IdentityProblem(result);
    }

    /// <summary>Emails a reset link if the account exists. Always returns 202 to avoid revealing which emails exist.</summary>
    [HttpPost("forgot-password"), EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(dto.Email);
        if (user is not null)
        {
            var token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(await users.GeneratePasswordResetTokenAsync(user)));
            var site = (config["Site:PublicUrl"] ?? "http://localhost:5173").TrimEnd('/');
            var link = $"{site}/admin/reset-password?email={Uri.EscapeDataString(dto.Email)}&token={token}";
            var sent = await email.SendAsync(dto.Email, "Reset your admin password",
                $"A password reset was requested for your account.\n\nReset link (valid for a limited time):\n{link}\n\nIf you did not request this, you can ignore this email.", ct);
            if (!sent) logger.LogWarning("Password reset requested but email is not configured; no message sent.");
        }
        return Accepted();
    }

    [HttpPost("reset-password"), EnableRateLimiting("auth")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email);
        if (user is null) return BadRequest(Problem("The reset link is invalid or has expired."));
        string token;
        try { token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token)); }
        catch (FormatException) { return BadRequest(Problem("The reset link is invalid or has expired.")); }
        var result = await users.ResetPasswordAsync(user, token, dto.NewPassword);
        if (!result.Succeeded) return IdentityProblem(result);
        await users.UpdateSecurityStampAsync(user);
        return NoContent();
    }

    private async Task<ApplicationUser?> CurrentUserAsync()
    {
        var id = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return id is null ? null : await users.FindByIdAsync(id);
    }

    private static ProblemDetails Problem(string title) => new() { Title = title };

    private ActionResult IdentityProblem(IdentityResult result) => ValidationProblem(new ValidationProblemDetails(
        new Dictionary<string, string[]> { ["password"] = result.Errors.Select(e => e.Description).ToArray() }));
}

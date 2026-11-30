using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Vintage.Application.Common;
using Vintage.Infrastructure.Data;

namespace Vintage.Api.Infrastructure;

public static class Policies
{
    public const string ManageContent = nameof(ManageContent);
    public const string ManageEnquiries = nameof(ManageEnquiries);
    public const string ManageSettings = nameof(ManageSettings);
}

/// <summary>Maps exceptions to RFC 7807 problem responses without leaking stack traces or internals.</summary>
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        ProblemDetails pd = ex switch
        {
            AppValidationException v => new ValidationProblemDetails(v.Errors)
                { Status = 400, Title = "Please check the highlighted fields." },
            NotFoundException => new ProblemDetails { Status = 404, Title = ex.Message },
            ConflictException => new ProblemDetails { Status = 409, Title = ex.Message },
            BadHttpRequestException b => new ProblemDetails { Status = b.StatusCode, Title = "The request was not valid." },
            OperationCanceledException => new ProblemDetails { Status = 499, Title = "Request cancelled." },
            _ => new ProblemDetails { Status = 500, Title = "Something went wrong on our side. Please try again later." },
        };
        if (pd.Status >= 500) logger.LogError(ex, "Unhandled exception for {Method} {Path}", ctx.Request.Method, ctx.Request.Path);
        else logger.LogInformation("Request failed with {Status}: {Message}", pd.Status, ex.Message);

        ctx.Response.StatusCode = pd.Status ?? 500;
        return await problems.TryWriteAsync(new ProblemDetailsContext { HttpContext = ctx, ProblemDetails = pd, Exception = ex });
    }
}

public class JwtOptions
{
    public string Issuer { get; set; } = "Vintage.Api";
    public string Audience { get; set; } = "Vintage.Web";
    /// <summary>Set via user-secrets / environment. Never commit.</summary>
    public string SigningKey { get; set; } = "";
    public int ExpiryMinutes { get; set; } = 120;
}

public record AuthTokenDto(string Token, DateTime ExpiresAt, string Email, string? DisplayName, IList<string> Roles);

public class TokenService(IOptions<JwtOptions> options, UserManager<ApplicationUser> users)
{
    private const string StampClaim = "stamp";

    public async Task<AuthTokenDto> CreateAsync(ApplicationUser user)
    {
        var o = options.Value;
        var roles = await users.GetRolesAsync(user);
        var stamp = await users.GetSecurityStampAsync(user);
        var expires = DateTime.UtcNow.AddMinutes(o.ExpiryMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(StampClaim, stamp),
        };
        claims.AddRange(roles.Select(r => new Claim("role", r)));
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(o.SigningKey)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(o.Issuer, o.Audience, claims, expires: expires, signingCredentials: creds);
        return new AuthTokenDto(new JwtSecurityTokenHandler().WriteToken(token), expires, user.Email ?? "", user.DisplayName, roles);
    }

    public static async Task ValidateSecurityStampAsync(TokenValidatedContext ctx)
    {
        var userManager = ctx.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        var id = ctx.Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var stamp = ctx.Principal?.FindFirstValue(StampClaim);
        var user = id is null ? null : await userManager.FindByIdAsync(id);
        if (user is null || stamp is null || stamp != await userManager.GetSecurityStampAsync(user) || await userManager.IsLockedOutAsync(user))
            ctx.Fail("Session is no longer valid.");
    }
}

/// <summary>Adds the Bearer scheme to the OpenAPI document so admin endpoints can be tried in Scalar.</summary>
internal sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", In = ParameterLocation.Header,
        };
        return Task.CompletedTask;
    }
}

using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vintage.Application.Abstractions;

namespace Vintage.Infrastructure.Services;

public class EmailOptions
{
    public bool Enabled { get; set; }
    public string? SmtpHost { get; set; }
    public int SmtpPort { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string? Username { get; set; }
    /// <summary>Supply via user-secrets or environment variable Email__Password - never commit it.</summary>
    public string? Password { get; set; }
    public string? FromAddress { get; set; }
    public string FromName { get; set; } = "Navneet Singh Journeys";
    public string? AdminAddress { get; set; }
}

/// <summary>SMTP sender. Disabled by default; failures are logged and never thrown.</summary>
public class SmtpEmailSender(IOptions<EmailOptions> options, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private readonly EmailOptions _o = options.Value;

    public Task<bool> SendToAdminAsync(string subject, string textBody, CancellationToken ct = default) =>
        string.IsNullOrWhiteSpace(_o.AdminAddress) ? Task.FromResult(false) : SendAsync(_o.AdminAddress, subject, textBody, ct);

    public async Task<bool> SendAsync(string to, string subject, string textBody, CancellationToken ct = default)
    {
        if (!_o.Enabled || string.IsNullOrWhiteSpace(_o.SmtpHost) || string.IsNullOrWhiteSpace(_o.FromAddress))
        {
            logger.LogInformation("Email disabled or not configured; skipped message '{Subject}'", subject);
            return false;
        }
        try
        {
            using var client = new SmtpClient(_o.SmtpHost, _o.SmtpPort) { EnableSsl = _o.UseSsl };
            if (!string.IsNullOrWhiteSpace(_o.Username))
                client.Credentials = new NetworkCredential(_o.Username, _o.Password);
            using var msg = new MailMessage(new MailAddress(_o.FromAddress, _o.FromName), new MailAddress(to))
            {
                Subject = subject, Body = textBody, IsBodyHtml = false,
            };
            await client.SendMailAsync(msg, ct);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send email '{Subject}'", subject);
            return false;
        }
    }
}

using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Epoch.Infrastructure.Email;

public interface IEmailSender
{
    Task SendVerificationCodeAsync(string toEmail, string code, CancellationToken ct = default);
}

public class SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private readonly SmtpOptions _options = options.Value;

    public async Task SendVerificationCodeAsync(string toEmail, string code, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Host))
        {
            // No SMTP configured (e.g. local dev): log instead of failing so the
            // verification flow remains testable without a mail server.
            logger.LogInformation("SMTP not configured; verification code for {Email} is {Code}", toEmail, code);
            return;
        }

        using var message = new MailMessage(_options.From, toEmail)
        {
            Subject = "Your Epoch verification code",
            Body = $"Your verification code is {code}. It expires in 15 minutes.",
            IsBodyHtml = false
        };

        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_options.User, _options.Password)
        };

        await client.SendMailAsync(message, ct);
    }
}

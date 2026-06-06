using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Mjml.Net;

namespace Epoch.Infrastructure.Email;

public interface IEmailSender
{
    Task SendVerificationCodeAsync(string toEmail, string code, CancellationToken ct = default);
}

public class SmtpEmailSender(
    IOptions<SmtpOptions> options,
    ILogger<SmtpEmailSender> logger,
    IMjmlRenderer mjml) : IEmailSender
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

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_options.From));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = EmailTemplates.VerificationSubject;
        message.Body = BuildBody(
            EmailTemplates.VerificationMjml(code, EmailTemplates.VerificationTtlMinutes),
            EmailTemplates.VerificationText(code, EmailTemplates.VerificationTtlMinutes));

        using var client = new SmtpClient();
        await client.ConnectAsync(_options.Host, _options.Port, SecureSocketOptions.Auto, ct);
        await client.AuthenticateAsync(_options.User, _options.Password, ct);
        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);
    }

    // Compiles MJML to responsive HTML and pairs it with a plain-text fallback
    // as a multipart/alternative body for broad email-client support.
    private MimeEntity BuildBody(string mjmlSource, string plainText)
    {
        var html = mjml.Render(mjmlSource, new MjmlOptions { Beautify = false }).Html;
        var builder = new BodyBuilder
        {
            HtmlBody = html,
            TextBody = plainText,
        };
        return builder.ToMessageBody();
    }
}

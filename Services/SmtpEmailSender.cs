using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Studify.Common.Exceptions;
using Studify.Common.Settings;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly IOptionsMonitor<EmailSettings> _settingsMonitor;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptionsMonitor<EmailSettings> settingsMonitor, ILogger<SmtpEmailSender> logger)
    {
        _settingsMonitor = settingsMonitor;
        _logger = logger;
    }

    public bool IsSmtpConfigured => _settingsMonitor.CurrentValue.IsConfigured;

    public async Task SendAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken ct = default)
    {
        var settings = _settingsMonitor.CurrentValue;

        // Development fallback when Brevo / SMTP credentials have not been configured yet
        if (!settings.IsConfigured)
        {
            _logger.LogInformation(
                "[DEV EMAIL SIMULATED] To: {ToName} <{ToEmail}> | Subject: {Subject}\n--- BODY ---\n{Body}\n------------",
                toName, toEmail, subject, htmlBody);
            return;
        }

        await SendViaMailKitAsync(settings, toEmail, toName, subject, htmlBody, ct);
    }

    public async Task SendLiveAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken ct = default)
    {
        var settings = _settingsMonitor.CurrentValue;

        if (!settings.IsConfigured)
        {
            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(settings.Host)) missing.Add("Email:Host");
            if (string.IsNullOrWhiteSpace(settings.UserName)) missing.Add("Email:UserName");
            if (string.IsNullOrWhiteSpace(settings.Password)) missing.Add("Email:Password");
            if (string.IsNullOrWhiteSpace(settings.FromEmail)) missing.Add("Email:FromEmail");

            throw new BadRequestException(
                $"Brevo SMTP is not configured yet. Missing setting(s): {string.Join(", ", missing)}.");
        }

        await SendViaMailKitAsync(settings, toEmail, toName, subject, htmlBody, ct);
    }

    private static async Task SendViaMailKitAsync(
        EmailSettings settings,
        string toEmail,
        string toName,
        string subject,
        string htmlBody,
        CancellationToken ct)
    {
        var message = new MimeMessage();
        var fromName = string.IsNullOrWhiteSpace(settings.FromName) ? "Studify Scholarships" : settings.FromName.Trim();
        message.From.Add(new MailboxAddress(fromName, settings.FromEmail.Trim()));

        var cleanTo = toEmail.Trim();
        var cleanToName = string.IsNullOrWhiteSpace(toName) ? cleanTo : toName.Trim();
        message.To.Add(new MailboxAddress(cleanToName, cleanTo));

        if (!string.IsNullOrWhiteSpace(settings.ReplyToEmail))
        {
            message.ReplyTo.Add(MailboxAddress.Parse(settings.ReplyToEmail.Trim()));
        }

        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        var socketOptions = settings.EnableSsl
            ? (settings.Port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls)
            : SecureSocketOptions.StartTlsWhenAvailable;

        using var client = new SmtpClient { Timeout = 20_000 };
        await client.ConnectAsync(settings.Host.Trim(), settings.Port, socketOptions, ct);
        try
        {
            await client.AuthenticateAsync(settings.UserName.Trim(), settings.Password.Trim(), ct);
        }
        catch (AuthenticationException ex) when (ex.Message.Contains("Unauthorized IP", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Brevo SMTP rejected this machine's IP address (525: 5.7.1 Unauthorized IP address). Add your current public IP in Brevo -> Security -> Authorized IPs, or deactivate Authorized IPs for dynamic connections.",
                ex);
        }
        await client.SendAsync(message, ct);
        await client.DisconnectAsync(quit: true, ct);
    }
}

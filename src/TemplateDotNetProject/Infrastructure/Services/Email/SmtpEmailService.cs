using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.Infrastructure.Services.Email;

public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(EmailSettings settings, ILogger<SmtpEmailService> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    public async Task SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
            email.To.Add(MailboxAddress.Parse(message.To));
            email.Subject = message.Subject;

            email.Body = new BodyBuilder
            {
                HtmlBody = message.HtmlBody,
                TextBody = message.Body
            }.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _settings.Host,
                _settings.Port,
                SecureSocketOptions.Auto,
                cancellationToken);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await smtp.AuthenticateAsync(
                    _settings.Username,
                    _settings.Password,
                    cancellationToken);
            }

            await smtp.SendAsync(email, cancellationToken);
            await smtp.DisconnectAsync(quit: true, cancellationToken);

            _logger.LogInformation("Email sent to {Recipient}", message.To);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to send email to {Recipient}", message.To);
            throw;
        }
    }
}

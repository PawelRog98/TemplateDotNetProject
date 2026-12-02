using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.Infrastructure.Services.Email;

/// <summary>Development fallback: prints the message instead of sending it.</summary>
public class LogEmailService : IEmailService
{
    private readonly ILogger<LogEmailService> _logger;

    public LogEmailService(ILogger<LogEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning(
            "EMAIL DISABLED. To={To} Subject={Subject} Body={Body}",
            message.To,
            message.Subject,
            message.HtmlBody);

        return Task.CompletedTask;
    }
}

using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.Domain.Interfaces;

public interface IEmailService
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}

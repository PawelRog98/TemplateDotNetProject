using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.IntegrationTests.Fixtures;

public class FakeEmailService : IEmailService
{
    public List<EmailMessage> Messages { get; } = [];

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        Messages.Add(message);
        return Task.CompletedTask;
    }

    public string? LastVerificationCode()
    {
        var html = Messages.LastOrDefault()?.HtmlBody;
        if (html is null)
        {
            return null;
        }

        var match = System.Text.RegularExpressions.Regex.Match(html, @"\b\d{6}\b");
        return match.Success ? match.Value : null;
    }
}

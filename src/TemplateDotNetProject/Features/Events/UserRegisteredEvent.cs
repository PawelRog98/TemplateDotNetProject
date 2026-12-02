using MediatR;
using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.Features.Events;

public record UserRegisteredEvent(string Email, string Code) : INotification;

public class UserRegisteredEventHandler : INotificationHandler<UserRegisteredEvent>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<UserRegisteredEventHandler> _logger;

    public UserRegisteredEventHandler(
        IEmailService emailService,
        ILogger<UserRegisteredEventHandler> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(
        UserRegisteredEvent notification,
        CancellationToken cancellationToken)
    {
        var html = $"""
            <div style="font-family: sans-serif; max-width: 480px; margin: 0 auto;">
              <h2>Verify your email</h2>
              <p>Your verification code is:</p>
              <p style="font-size: 32px; font-weight: bold; letter-spacing: 8px;">
                {notification.Code}
              </p>
              <p>This code expires in 10 minutes.</p>
              <p>If you did not create an account, ignore this email.</p>
            </div>
            """;

        try
        {
            await _emailService.SendAsync(new EmailMessage
            {
                To = notification.Email,
                Subject = "Verify your email",
                HtmlBody = html
            }, cancellationToken);
        }
        catch (Exception exception)
        {
            // The account already exists. A transient SMTP failure should be
            // visible in logs, not roll back a successful registration. The user
            // can request a new code from the activation screen.
            _logger.LogError(
                exception,
                "Failed to send verification email to {Email}.",
                notification.Email);
        }
    }
}

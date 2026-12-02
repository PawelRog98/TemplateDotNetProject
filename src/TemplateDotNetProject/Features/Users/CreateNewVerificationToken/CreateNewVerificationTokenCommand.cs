using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Abstractions;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Domain.Enums;
using TemplateDotNetProject.Features.Events;

namespace TemplateDotNetProject.Features.Users.CreateNewVerificationToken;

public record CreateNewVerificationTokenRequest(string Email);

public record Command(CreateNewVerificationTokenRequest Request) : IRequest<Unit>;

public class Handler : IRequestHandler<Command, Unit>
{
    private readonly AppDbContext _context;
    private readonly IMediator _mediator;
    private readonly TimeProvider _time;

    public Handler(AppDbContext context, IMediator mediator, TimeProvider time)
    {
        _context = context;
        _mediator = mediator;
        _time = time;
    }

    public async Task<Unit> Handle(
        Command command,
        CancellationToken cancellationToken)
    {
        var email = command.Request.Email.Trim().ToLowerInvariant();
        var now = _time.GetUtcNow().UtcDateTime;

        var user = await _context.Users
            .SingleOrDefaultAsync(x => x.Email == email, cancellationToken);

        // Always return the same result to avoid account enumeration.
        if (user is null || user.IsEmailConfirmed)
        {
            return Unit.Value;
        }

        var activeTokens = await _context.AuthTokens
            .Where(x =>
                x.UserId == user.Id &&
                x.Type == AuthTokenType.EmailVerification &&
                x.ConsumedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.ConsumedAtUtc = now;
        }

        var code = TokenHasher.NewVerificationCode();

        _context.AuthTokens.Add(new AuthToken
        {
            UserId = user.Id,
            TokenHash = TokenHasher.Hash(code),
            Type = AuthTokenType.EmailVerification,
            ExpiresAtUtc = now.AddMinutes(10),
            CreatedAtUtc = now
        });

        await _context.SaveChangesAsync(cancellationToken);

        await _mediator.Publish(
            new UserRegisteredEvent(user.Email, code),
            cancellationToken);

        return Unit.Value;
    }
}

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Request.Email).NotEmpty().EmailAddress().MaximumLength(256);
    }
}

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Abstractions;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Enums;
using TemplateDotNetProject.Domain.Exceptions;

namespace TemplateDotNetProject.Features.Users.ActivateAccount;

public record ActivateAccountRequest(string Email, string Code);

public record Command(ActivateAccountRequest Request) : IRequest<Unit>;

public class Handler : IRequestHandler<Command, Unit>
{
    private readonly AppDbContext _context;
    private readonly TimeProvider _time;

    public Handler(AppDbContext context, TimeProvider time)
    {
        _context = context;
        _time = time;
    }

    public async Task<Unit> Handle(
        Command command,
        CancellationToken cancellationToken)
    {
        var email = command.Request.Email.Trim().ToLowerInvariant();
        var hash = TokenHasher.Hash(command.Request.Code.Trim());
        var now = _time.GetUtcNow().UtcDateTime;

        var token = await _context.AuthTokens
            .Include(x => x.User)
            .SingleOrDefaultAsync(x =>
                x.TokenHash == hash &&
                x.Type == AuthTokenType.EmailVerification &&
                x.ConsumedAtUtc == null &&
                x.ExpiresAtUtc > now &&
                x.User.Email == email,
                cancellationToken);

        if (token is null)
        {
            throw new BadAuthenticationException("Invalid or expired verification code.");
        }

        token.ConsumedAtUtc = now;
        token.User.IsEmailConfirmed = true;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Request.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Request.Code).NotEmpty().Length(6).Matches("^[0-9]{6}$");
    }
}

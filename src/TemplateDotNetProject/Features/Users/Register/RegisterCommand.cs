using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Abstractions;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Domain.Enums;
using TemplateDotNetProject.Domain.Exceptions;
using TemplateDotNetProject.Features.Events;

namespace TemplateDotNetProject.Features.Users.Register;

public record RegisterRequest(
    string Email,
    string Password,
    string ConfirmPassword,
    string PublicNick,
    string FirstName,
    string LastName);

public record RegisterResult(Guid UserId);

public record Command(RegisterRequest Register) : IRequest<RegisterResult>;

public class Handler : IRequestHandler<Command, RegisterResult>
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMediator _mediator;
    private readonly TimeProvider _time;

    public Handler(
        AppDbContext context,
        IPasswordHasher<User> passwordHasher,
        IMediator mediator,
        TimeProvider time)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _mediator = mediator;
        _time = time;
    }

    public async Task<RegisterResult> Handle(
        Command command,
        CancellationToken cancellationToken)
    {
        var request = command.Register;
        var email = request.Email.Trim().ToLowerInvariant();
        var now = _time.GetUtcNow().UtcDateTime;

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        User user;
        string code;

        try
        {
            var exists = await _context.Users
                .AnyAsync(x => x.Email == email, cancellationToken);

            if (exists)
            {
                throw new BadRequestException("A user with this email already exists.");
            }

            var nick = request.PublicNick.Trim();

            var nickTaken = await _context.Users
                .AnyAsync(x => x.PublicNick == nick, cancellationToken);

            if (nickTaken)
            {
                throw new BadRequestException("This public nick is already taken.");
            }

            var role = await _context.Roles
                .SingleOrDefaultAsync(x => x.Name == RoleNames.User, cancellationToken)
                ?? throw new InvalidOperationException(
                    "Default role is missing. Run the database seeder or migrations first.");

            user = new User
            {
                Email = email,
                PublicNick = nick,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                RoleId = role.Id,
                IsEmailConfirmed = false,
                CreatedAtUtc = now
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            code = TokenHasher.NewVerificationCode();

            _context.AuthTokens.Add(new AuthToken
            {
                UserId = user.Id,
                TokenHash = TokenHasher.Hash(code),
                Type = AuthTokenType.EmailVerification,
                ExpiresAtUtc = now.AddMinutes(10),
                CreatedAtUtc = now
            });

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        await _mediator.Publish(
            new UserRegisteredEvent(user.Email, code),
            cancellationToken);

        return new RegisterResult(user.PublicId);
    }
}

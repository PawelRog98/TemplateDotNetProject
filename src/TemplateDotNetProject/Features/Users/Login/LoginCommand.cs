using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Domain.Exceptions;
using TemplateDotNetProject.Domain.Interfaces;

namespace TemplateDotNetProject.Features.Users.Login;

public record LoginRequest(string Email, string Password);

public record Command(LoginRequest Login) : IRequest<AuthTokenDto>;

public class AuthTokenDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAtUtc { get; set; }
    public string UserNick { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}

public class Handler : IRequestHandler<Command, AuthTokenDto>
{
    private readonly AppDbContext _context;
    private readonly IAuthService _authService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public Handler(
        AppDbContext context,
        IAuthService authService,
        IPasswordHasher<User> passwordHasher,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _authService = authService;
        _passwordHasher = passwordHasher;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthTokenDto> Handle(
        Command command,
        CancellationToken cancellationToken)
    {
        var email = command.Login.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .Include(x => x.Role)
            .SingleOrDefaultAsync(x => x.Email == email, cancellationToken);

        if (user is null)
        {
            throw new BadAuthenticationException("Invalid email or password.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            command.Login.Password);

        if (verification == PasswordVerificationResult.Failed)
        {
            throw new BadAuthenticationException("Invalid email or password.");
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, command.Login.Password);
            await _context.SaveChangesAsync(cancellationToken);
        }

        if (!user.IsEmailConfirmed)
        {
            throw new NotActiveUserException();
        }

        var http = _httpContextAccessor.HttpContext;
        var tokens = await _authService.IssueAsync(
            user,
            http?.Connection.RemoteIpAddress?.ToString(),
            http?.Request.Headers.UserAgent.ToString(),
            cancellationToken);

        return new AuthTokenDto
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshToken,
            AccessTokenExpiresAtUtc = tokens.AccessTokenExpiresAtUtc,
            UserNick = tokens.UserNick,
            UserId = tokens.UserPublicId.ToString()
        };
    }
}

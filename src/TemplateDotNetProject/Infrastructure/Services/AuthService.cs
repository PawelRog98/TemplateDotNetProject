using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TemplateDotNetProject.Domain.Abstractions;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Domain.Exceptions;
using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly JwtSettings _settings;
    private readonly TimeProvider _time;

    public AuthService(AppDbContext context, JwtSettings settings, TimeProvider time)
    {
        _context = context;
        _settings = settings;
        _time = time;
    }

    public async Task<AuthTokenModel> IssueAsync(
        User user,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken)
    {
        var now = _time.GetUtcNow().UtcDateTime;
        var accessToken = CreateAccessToken(user, now);
        var refreshToken = TokenHasher.NewRefreshToken();

        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = TokenHasher.Hash(refreshToken),
            ExpiresAtUtc = now.AddDays(_settings.RefreshTokenDays),
            CreatedAtUtc = now,
            CreatedByIp = ipAddress,
            UserAgent = userAgent
        });

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthTokenModel(
            accessToken,
            refreshToken,
            now.AddMinutes(_settings.JwtExpireMinutes),
            user.PublicNick,
            user.PublicId);
    }

    public async Task<AuthTokenModel> RefreshAsync(
        string refreshToken,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken)
    {
        var now = _time.GetUtcNow().UtcDateTime;
        var tokenHash = TokenHasher.Hash(refreshToken);

        var stored = await _context.RefreshTokens
            .Include(x => x.User)
            .ThenInclude(x => x.Role)
            .SingleOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

        if (stored is null)
        {
            throw new BadAuthenticationException("Invalid refresh token.");
        }

        // Reuse of a rotated/revoked token is a strong signal of theft.
        if (stored.RevokedAtUtc is not null)
        {
            await RevokeAllAsync(stored.UserId, cancellationToken);
            throw new BadAuthenticationException("Refresh token has been revoked.");
        }

        if (stored.ExpiresAtUtc <= now)
        {
            throw new BadAuthenticationException("Refresh token has expired.");
        }

        if (!stored.User.IsEmailConfirmed)
        {
            throw new NotActiveUserException();
        }

        var newRefreshToken = TokenHasher.NewRefreshToken();
        var newRefreshHash = TokenHasher.Hash(newRefreshToken);

        stored.RevokedAtUtc = now;
        stored.ReplacedByTokenHash = newRefreshHash;

        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = stored.UserId,
            TokenHash = newRefreshHash,
            ExpiresAtUtc = now.AddDays(_settings.RefreshTokenDays),
            CreatedAtUtc = now,
            CreatedByIp = ipAddress,
            UserAgent = userAgent
        });

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthTokenModel(
            CreateAccessToken(stored.User, now),
            newRefreshToken,
            now.AddMinutes(_settings.JwtExpireMinutes),
            stored.User.PublicNick,
            stored.User.PublicId);
    }

    public async Task RevokeAllAsync(long userId, CancellationToken cancellationToken)
    {
        var now = _time.GetUtcNow().UtcDateTime;

        var activeTokens = await _context.RefreshTokens
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = now;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private string CreateAccessToken(User user, DateTime now)
    {
        if (user.Role is null)
        {
            throw new InvalidOperationException("User role must be loaded before issuing a token.");
        }

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new("public_id", user.PublicId.ToString()),
            new(ClaimTypes.Name, user.PublicNick),
            new(ClaimTypes.Role, user.Role.Name),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.JwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.JwtIssuer,
            audience: _settings.JwtAudience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_settings.JwtExpireMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

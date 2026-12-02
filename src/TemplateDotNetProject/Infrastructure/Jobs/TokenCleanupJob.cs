using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Data;

namespace TemplateDotNetProject.Infrastructure.Jobs;

/// <summary>
/// Universal housekeeping job. It removes credentials that can no longer be used:
/// expired/revoked refresh tokens and consumed/expired auth tokens.
/// </summary>
public class TokenCleanupJob
{
    private readonly AppDbContext _context;
    private readonly ILogger<TokenCleanupJob> _logger;

    public TokenCleanupJob(AppDbContext context, ILogger<TokenCleanupJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        try
        {
            var now = DateTime.UtcNow;

            var refreshTokens = await _context.RefreshTokens
                .Where(x => x.ExpiresAtUtc <= now || x.RevokedAtUtc != null)
                .ExecuteDeleteAsync();

            var authTokens = await _context.AuthTokens
                .Where(x => x.ExpiresAtUtc <= now || x.ConsumedAtUtc != null)
                .ExecuteDeleteAsync();

            if (refreshTokens + authTokens > 0)
            {
                _logger.LogInformation(
                    "Token cleanup removed {RefreshTokens} refresh tokens and {AuthTokens} auth tokens.",
                    refreshTokens,
                    authTokens);
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Token cleanup job failed.");
            throw;
        }
    }
}

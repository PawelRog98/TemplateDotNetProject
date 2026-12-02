using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.Domain.Interfaces;

public interface IAuthService
{
    Task<AuthTokenModel> IssueAsync(
        User user,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken);

    Task<AuthTokenModel> RefreshAsync(
        string refreshToken,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken);

    Task RevokeAllAsync(long userId, CancellationToken cancellationToken);
}

namespace TemplateDotNetProject.Domain.Models;

public record AuthTokenModel(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    string UserNick,
    Guid UserPublicId);

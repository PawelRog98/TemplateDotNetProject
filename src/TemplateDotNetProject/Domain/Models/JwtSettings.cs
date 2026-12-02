namespace TemplateDotNetProject.Domain.Models;

public class JwtSettings
{
    public string JwtKey { get; set; } = string.Empty;
    public string JwtIssuer { get; set; } = string.Empty;
    public string JwtAudience { get; set; } = string.Empty;
    public int JwtExpireMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 30;
}

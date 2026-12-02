using TemplateDotNetProject.Domain.Abstractions;

namespace TemplateDotNetProject.Domain.Entities;

public class RefreshToken : ICommonData
{
    public long Id { get; set; }
    public Guid PublicId { get; set; }

    public long UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>SHA-256 hash of the opaque token. Never store the raw value.</summary>
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAtUtc { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public string? CreatedByIp { get; set; }
    public string? UserAgent { get; set; }

    public bool IsActive => RevokedAtUtc is null && ExpiresAtUtc > DateTime.UtcNow;
}

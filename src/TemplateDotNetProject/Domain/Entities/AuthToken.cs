using TemplateDotNetProject.Domain.Abstractions;
using TemplateDotNetProject.Domain.Enums;

namespace TemplateDotNetProject.Domain.Entities;

public class AuthToken : ICommonData
{
    public long Id { get; set; }
    public Guid PublicId { get; set; }

    public long UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>SHA-256 hash of the emailed code or reset token.</summary>
    public string TokenHash { get; set; } = string.Empty;

    public AuthTokenType Type { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ConsumedAtUtc { get; set; }
}

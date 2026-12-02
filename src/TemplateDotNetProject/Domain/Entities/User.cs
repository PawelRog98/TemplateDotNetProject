using TemplateDotNetProject.Domain.Abstractions;

namespace TemplateDotNetProject.Domain.Entities;

public class User : ICommonData
{
    public long Id { get; set; }
    public Guid PublicId { get; set; }

    public string Email { get; set; } = string.Empty;
    public string PublicNick { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsEmailConfirmed { get; set; }

    public long RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedAtUtc { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<AuthToken> AuthTokens { get; set; } = new List<AuthToken>();
    public ICollection<UserPermission> ExtraPermissions { get; set; } = new List<UserPermission>();
}

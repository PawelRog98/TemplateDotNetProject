namespace TemplateDotNetProject.Domain.Interfaces;

public interface ICurrentUser
{
    long? UserId { get; }
    Guid? PublicId { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}

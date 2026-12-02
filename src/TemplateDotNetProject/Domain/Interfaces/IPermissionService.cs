namespace TemplateDotNetProject.Domain.Interfaces;

public interface IPermissionService
{
    Task<IReadOnlySet<string>> GetPermissions(long userId, CancellationToken cancellationToken);
    Task<bool> HasPermission(long userId, string permission, CancellationToken cancellationToken);
    void Invalidate(long userId);
}

using TemplateDotNetProject.Domain.Permissions;

namespace TemplateDotNetProject.Domain.Interfaces;

public interface IPermissionRegistry
{
    IEnumerable<PermissionDefinition> GetAll();
    IReadOnlySet<string> GetExpanded(string permission);
}

using TemplateDotNetProject.Domain.Abstractions;

namespace TemplateDotNetProject.Domain.Entities;

public class Role : ICommonData
{
    public long Id { get; set; }
    public Guid PublicId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

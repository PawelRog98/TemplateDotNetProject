namespace TemplateDotNetProject.Domain.Permissions;

public record PermissionDefinition(string Code, string Name, params string[] Implies);

public static class Permissions
{
    public static readonly IReadOnlyList<string> All =
    [
        Users.View.Code,
        Users.Manage.Code
    ];

    public static class Users
    {
        public static readonly PermissionDefinition View =
            new("users.view", "View users");

        public static readonly PermissionDefinition Manage =
            new("users.manage", "Manage users", View.Code);
    }
}

using FluentAssertions;
using TemplateDotNetProject.Domain.Permissions;
using TemplateDotNetProject.Infrastructure.Services.Authorization;
using Xunit;

namespace TemplateDotNetProject.UnitTests.Domain;

public class PermissionRegistryTests
{
    private readonly PermissionRegistry _registry = new();

    [Fact]
    public void Registry_contains_all_documented_permissions()
    {
        var codes = _registry.GetAll().Select(x => x.Code).ToList();

        codes.Should().BeEquivalentTo(Permissions.All);
    }

    [Fact]
    public void Manage_implies_view()
    {
        var expanded = _registry.GetExpanded(Permissions.Users.Manage.Code);

        expanded.Should().Contain(Permissions.Users.View.Code);
    }

    [Fact]
    public void Unknown_permission_throws()
    {
        var action = () => _registry.GetExpanded("unknown.permission");

        action.Should().Throw<InvalidOperationException>();
    }
}

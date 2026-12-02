using Microsoft.AspNetCore.Authorization;
using TemplateDotNetProject.Domain.Interfaces;

namespace TemplateDotNetProject.Infrastructure.Services.Authorization;

public class PermissionAuthorizationHandler
    : AuthorizationHandler<PermissionRequirement>
{
    private readonly ICurrentUser _currentUser;
    private readonly IPermissionService _permissionService;

    public PermissionAuthorizationHandler(
        ICurrentUser currentUser,
        IPermissionService permissionService)
    {
        _currentUser = currentUser;
        _permissionService = permissionService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return;
        }

        if (await _permissionService.HasPermission(
                userId.Value,
                requirement.Permission,
                CancellationToken.None))
        {
            context.Succeed(requirement);
        }
    }
}

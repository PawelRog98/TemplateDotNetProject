using MediatR;
using TemplateDotNetProject.Domain.Interfaces;

namespace TemplateDotNetProject.Features.Users.GetPermissions;

public record GetPermissionsQuery(long UserId) : IRequest<UserPermissionsDto>;

public class UserPermissionsDto
{
    public List<string> Permissions { get; set; } = [];
}

public class Handler : IRequestHandler<GetPermissionsQuery, UserPermissionsDto>
{
    private readonly IPermissionService _permissionService;

    public Handler(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    public async Task<UserPermissionsDto> Handle(
        GetPermissionsQuery query,
        CancellationToken cancellationToken)
    {
        var permissions = await _permissionService
            .GetPermissions(query.UserId, cancellationToken);

        return new UserPermissionsDto
        {
            Permissions = permissions.OrderBy(x => x).ToList()
        };
    }
}

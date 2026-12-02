using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Domain.Enums;
using TemplateDotNetProject.Domain.Interfaces;

namespace TemplateDotNetProject.Infrastructure.Services.Authorization;

public class PermissionsSynchronizer : IPermissionsSynchronizer
{
    private readonly AppDbContext _context;
    private readonly IPermissionRegistry _registry;

    public PermissionsSynchronizer(AppDbContext context, IPermissionRegistry registry)
    {
        _context = context;
        _registry = registry;
    }

    public async Task Synchronize(CancellationToken cancellationToken)
    {
        var definitions = _registry.GetAll().ToList();
        var existing = await _context.Permissions
            .ToDictionaryAsync(x => x.Code, StringComparer.Ordinal, cancellationToken);

        var changed = false;

        foreach (var definition in definitions)
        {
            if (existing.TryGetValue(definition.Code, out var permission))
            {
                if (permission.Name != definition.Name || !permission.IsActive)
                {
                    permission.Name = definition.Name;
                    permission.IsActive = true;
                    changed = true;
                }
            }
            else
            {
                _context.Permissions.Add(new Permission
                {
                    Code = definition.Code,
                    Name = definition.Name,
                    IsActive = true
                });
                changed = true;
            }
        }

        foreach (var permission in existing.Values)
        {
            if (definitions.All(x => x.Code != permission.Code) && permission.IsActive)
            {
                permission.IsActive = false;
                changed = true;
            }
        }

        if (changed)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        await GrantAllToAdministratorAsync(cancellationToken);
    }

    private async Task GrantAllToAdministratorAsync(CancellationToken cancellationToken)
    {
        var adminRole = await _context.Roles
            .SingleOrDefaultAsync(x => x.Name == RoleNames.Administrator, cancellationToken);

        if (adminRole is null)
        {
            return;
        }

        var granted = await _context.RolePermissions
            .Where(x => x.RoleId == adminRole.Id)
            .Select(x => x.PermissionId)
            .ToListAsync(cancellationToken);

        var missing = await _context.Permissions
            .Where(x => x.IsActive && !granted.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (missing.Count == 0)
        {
            return;
        }

        _context.RolePermissions.AddRange(missing.Select(permissionId => new RolePermission
        {
            RoleId = adminRole.Id,
            PermissionId = permissionId
        }));

        await _context.SaveChangesAsync(cancellationToken);
    }
}

using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Interfaces;

namespace TemplateDotNetProject.Domain.Repositories;

public class PermissionsRepository : IPermissionsRepository
{
    private readonly AppDbContext _context;

    public PermissionsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<string>> GetAllPermissionsForUser(
        long userId,
        CancellationToken cancellationToken)
    {
        var rolePermissions = _context.Users
            .Where(x => x.Id == userId)
            .SelectMany(x => x.Role.RolePermissions)
            .Where(x => x.Permission.IsActive)
            .Select(x => x.Permission.Code);

        var extraPermissions = _context.UserPermissions
            .Where(x => x.UserId == userId && x.Permission.IsActive)
            .Select(x => x.Permission.Code);

        return await rolePermissions
            .Union(extraPermissions)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}

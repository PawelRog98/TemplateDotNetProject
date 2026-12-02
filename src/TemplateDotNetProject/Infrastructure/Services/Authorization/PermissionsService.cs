using Microsoft.Extensions.Caching.Memory;
using TemplateDotNetProject.Domain.Interfaces;

namespace TemplateDotNetProject.Infrastructure.Services.Authorization;

public class PermissionsService : IPermissionService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    private readonly IMemoryCache _cache;
    private readonly IPermissionsRepository _repository;
    private readonly IPermissionRegistry _registry;

    public PermissionsService(
        IMemoryCache cache,
        IPermissionsRepository repository,
        IPermissionRegistry registry)
    {
        _cache = cache;
        _repository = repository;
        _registry = registry;
    }

    public async Task<IReadOnlySet<string>> GetPermissions(
        long userId,
        CancellationToken cancellationToken)
    {
        var key = CacheKey(userId);

        if (_cache.TryGetValue(key, out HashSet<string>? cached) && cached is not null)
        {
            return cached;
        }

        var permissions = await BuildAsync(userId, cancellationToken);
        _cache.Set(key, permissions, CacheDuration);
        return permissions;
    }

    public async Task<bool> HasPermission(
        long userId,
        string permission,
        CancellationToken cancellationToken)
    {
        var permissions = await GetPermissions(userId, cancellationToken);
        return permissions.Contains(permission);
    }

    public void Invalidate(long userId) => _cache.Remove(CacheKey(userId));

    private async Task<HashSet<string>> BuildAsync(long userId, CancellationToken cancellationToken)
    {
        var assigned = await _repository.GetAllPermissionsForUser(userId, cancellationToken);
        var result = new HashSet<string>(StringComparer.Ordinal);

        foreach (var permission in assigned)
        {
            result.UnionWith(_registry.GetExpanded(permission));
        }

        return result;
    }

    private static string CacheKey(long userId) => $"permissions:{userId}";
}

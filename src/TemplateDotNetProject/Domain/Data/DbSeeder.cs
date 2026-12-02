using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Domain.Enums;
using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.Domain.Data;

public class DbSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IPermissionsSynchronizer _permissionsSynchronizer;
    private readonly SeedOptions _options;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(
        AppDbContext context,
        IPasswordHasher<User> passwordHasher,
        IPermissionsSynchronizer permissionsSynchronizer,
        SeedOptions options,
        ILogger<DbSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _permissionsSynchronizer = permissionsSynchronizer;
        _options = options;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // Baseline roles (Administrator, User) are created by the
        // SeedDefaultRoles migration. Migrations must run before the API starts.
        await _permissionsSynchronizer.Synchronize(cancellationToken);

        if (string.IsNullOrWhiteSpace(_options.AdminEmail) ||
            string.IsNullOrWhiteSpace(_options.AdminPassword))
        {
            _logger.LogWarning("Seed admin credentials are empty; skipping admin creation.");
            return;
        }

        var adminEmail = _options.AdminEmail.Trim().ToLowerInvariant();
        var adminRole = await _context.Roles
            .SingleOrDefaultAsync(x => x.Name == RoleNames.Administrator, cancellationToken)
            ?? throw new InvalidOperationException(
                "The Administrator role is missing. Run the database migrations first.");

        var admin = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == adminEmail, cancellationToken);

        if (admin is null)
        {
            admin = new User
            {
                Email = adminEmail,
                PublicNick = await GetAvailableAdminNickAsync(cancellationToken),
                FirstName = "Admin",
                LastName = "Account",
                RoleId = adminRole.Id,
                IsEmailConfirmed = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            admin.PasswordHash = _passwordHasher.HashPassword(admin, _options.AdminPassword);
            _context.Users.Add(admin);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Seeded administrator {Email}", adminEmail);
        }
        else
        {
            admin.RoleId = adminRole.Id;
            admin.IsEmailConfirmed = true;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<string> GetAvailableAdminNickAsync(CancellationToken cancellationToken)
    {
        foreach (var candidate in new[] { "admin", "administrator" })
        {
            if (!await _context.Users.AnyAsync(x => x.PublicNick == candidate, cancellationToken))
            {
                return candidate;
            }
        }

        return $"admin-{Guid.NewGuid():N}"[..16];
    }
}

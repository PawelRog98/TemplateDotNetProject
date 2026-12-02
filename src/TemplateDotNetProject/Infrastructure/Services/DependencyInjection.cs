using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Domain.Models;
using TemplateDotNetProject.Domain.Repositories;
using TemplateDotNetProject.Infrastructure.Jobs;
using TemplateDotNetProject.Infrastructure.Services.Authorization;
using TemplateDotNetProject.Infrastructure.Services.Email;

namespace TemplateDotNetProject.Infrastructure.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IPermissionsRepository, PermissionsRepository>();
        services.AddScoped<IPermissionService, PermissionsService>();
        services.AddScoped<IPermissionsSynchronizer, PermissionsSynchronizer>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddSingleton<IPermissionRegistry, PermissionRegistry>();

        var emailSettings = configuration
            .GetSection("EmailConfiguration")
            .Get<EmailSettings>() ?? new EmailSettings();
        services.AddSingleton(emailSettings);

        if (configuration.GetValue<bool>("Email:Enabled"))
        {
            services.AddScoped<IEmailService, SmtpEmailService>();
        }
        else
        {
            services.AddScoped<IEmailService, LogEmailService>();
        }

        var seedOptions = configuration.GetSection("Seed").Get<SeedOptions>() ?? new SeedOptions();
        services.AddSingleton(seedOptions);

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString)));

        if (configuration.GetValue("Jobs:Enabled", true))
        {
            services.AddHangfireServer();
        }

        services.AddScoped<TokenCleanupJob>();

        return services;
    }
}

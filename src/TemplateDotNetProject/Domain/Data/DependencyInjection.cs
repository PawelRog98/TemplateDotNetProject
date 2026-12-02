using Microsoft.EntityFrameworkCore;

namespace TemplateDotNetProject.Domain.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<DbSeeder>();

        return services;
    }
}

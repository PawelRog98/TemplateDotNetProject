using DotNetEnv;

namespace TemplateDotNetProject.Configuration;

public static class ConfigurationExtensions
{
    public static IConfigurationBuilder AddMainConfiguration(this IConfigurationBuilder builder)
    {
        var envFile = FindUpwards(".env");
        if (envFile is not null)
        {
            Env.Load(envFile);
        }
        else
        {
            Env.Load();
        }

        static string E(string key, string fallback = "")
        {
            var value = Environment.GetEnvironmentVariable(key);
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = E("SQL_CONN"),
            ["ConnectionStrings:RedisConnection"] = E("REDIS_CONN"),
            ["ApiUrls:MainUrl"] = E("API_URL"),

            ["JWTAuth:JwtKey"] = E("JWT_KEY"),
            ["JWTAuth:JwtIssuer"] = E("JWT_ISSUER"),
            ["JWTAuth:JwtAudience"] = E("JWT_AUDIENCE", E("JWT_ISSUER")),
            ["JWTAuth:JwtExpireMinutes"] = E("JWT_TIME_EXPIRE_MINUTES", "15"),
            ["JWTAuth:RefreshTokenDays"] = E("JWT_REFRESH_DAYS", "30"),

            ["Email:Enabled"] = E("EMAIL_ENABLED", "false"),
            ["EmailConfiguration:Host"] = E("EMAIL_HOST"),
            ["EmailConfiguration:Port"] = E("EMAIL_PORT", "587"),
            ["EmailConfiguration:Username"] = E("EMAIL_USERNAME"),
            ["EmailConfiguration:Password"] = E("EMAIL_PASSWORD"),
            ["EmailConfiguration:FromEmail"] = E("EMAIL"),
            ["EmailConfiguration:FromName"] = E("EMAIL_FROMNAME"),

            ["Seed:Enabled"] = E("SEED_DATA", "false"),
            ["Seed:AdminEmail"] = E("SEED_ADMIN_EMAIL"),
            ["Seed:AdminPassword"] = E("SEED_ADMIN_PASSWORD"),

            ["Jobs:Enabled"] = E("JOBS_ENABLED", "true"),
            ["Jobs:TokenCleanupMinutes"] = E("JOBS_TOKEN_CLEANUP_MINUTES", "60")
        };

        var corsUrls = E("CORS_URLS");
        if (!string.IsNullOrWhiteSpace(corsUrls))
        {
            var urls = corsUrls.Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            for (var i = 0; i < urls.Length; i++)
            {
                settings[$"CORS:CorsUrls:{i}"] = urls[i];
            }
        }

        return builder
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddInMemoryCollection(settings)
            .AddEnvironmentVariables();
    }

    private static string? FindUpwards(string fileName)
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var directory = new DirectoryInfo(start);

            while (directory is not null)
            {
                var candidate = Path.Combine(directory.FullName, fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }
        }

        return null;
    }
}

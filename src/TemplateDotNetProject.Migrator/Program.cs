using DotNetEnv;
using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace TemplateDotNetProject.Migrator;

public static class Program
{
    public static int Main(string[] args)
    {
        Env.Load();

        var connectionString = Environment.GetEnvironmentVariable("SQL_CONN");
        var operation = "migrate";
        var quantity = 1;

        foreach (var arg in args)
        {
            if (arg is "migrate" or "rollback" or "rollbackall")
            {
                operation = arg;
            }
            else if (int.TryParse(arg, out var parsed))
            {
                quantity = parsed;
            }
            else if (!string.IsNullOrWhiteSpace(arg))
            {
                connectionString = arg;
            }
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.Error.WriteLine(
                "SQL_CONN is missing. Set it in .env or pass it as an argument.");
            return 1;
        }

        if (!WaitForDatabase(connectionString))
        {
            Console.Error.WriteLine("Database did not become ready in time.");
            return 1;
        }

        using var provider = CreateServices(connectionString);
        using var scope = provider.CreateScope();

        return UpdateDatabase(scope.ServiceProvider, operation, quantity);
    }

    private static bool WaitForDatabase(
        string connectionString,
        int attempts = 30,
        int delaySeconds = 2)
    {
        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();

                if (attempt > 1)
                {
                    Console.WriteLine($"Database is ready after {attempt} attempts.");
                }

                return true;
            }
            catch (NpgsqlException exception)
            {
                Console.WriteLine(
                    $"Database is not ready (attempt {attempt}/{attempts}): {exception.Message}");

                if (attempt < attempts)
                {
                    Thread.Sleep(TimeSpan.FromSeconds(delaySeconds));
                }
            }
        }

        return false;
    }

    private static ServiceProvider CreateServices(string connectionString)
    {
        return new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(runner => runner
                .AddPostgres()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(Program).Assembly).For.Migrations())
            .AddLogging(logging => logging.AddFluentMigratorConsole())
            .BuildServiceProvider(false);
    }

    private static int UpdateDatabase(
        IServiceProvider serviceProvider,
        string operation,
        int quantity)
    {
        var runner = serviceProvider.GetRequiredService<IMigrationRunner>();

        switch (operation)
        {
            case "migrate":
                runner.MigrateUp();
                return 0;

            case "rollback":
                runner.Rollback(quantity);
                return 0;

            case "rollbackall":
                runner.RollbackToVersion(0);
                return 0;

            default:
                Console.Error.WriteLine("Use 'migrate', 'rollback <n>' or 'rollbackall'.");
                return 1;
        }
    }
}

using DotNet.Testcontainers.Builders;
using Microsoft.Extensions.DependencyInjection;
using TemplateDotNetProject.Domain.Data;
using Testcontainers.PostgreSql;
using Xunit;

namespace TemplateDotNetProject.IntegrationTests.Fixtures;

public sealed class IntegrationTestFixture : IAsyncLifetime
{
    private PostgreSqlContainer? _postgres;

    public FakeEmailService Email { get; } = new();
    public TemplateDotNetProjectApplicationFactory Factory { get; private set; } = null!;

    /// <summary>
    /// Integration tests need a Docker-compatible runtime. When none is
    /// available the tests are skipped instead of failing the whole suite.
    /// </summary>
    public bool Available { get; private set; }

    public string SkipReason { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        try
        {
            _postgres = new PostgreSqlBuilder("docker.io/library/postgres:16-alpine")
                .WithDatabase("templatedotnetproject_test")
                .WithUsername("templatedotnetproject")
                .WithPassword("templatedotnetproject_test_password")
                .Build();

            await _postgres.StartAsync();
        }
        catch (DockerUnavailableException exception)
        {
            Available = false;
            SkipReason = $"Docker is not available: {exception.Message}";
            return;
        }

        Available = true;
        var connectionString = _postgres.GetConnectionString();

        Environment.SetEnvironmentVariable("SQL_CONN", connectionString);
        Environment.SetEnvironmentVariable("JWT_KEY", "integration-test-key-with-at-least-32-bytes");
        Environment.SetEnvironmentVariable("JWT_ISSUER", "integration-tests");
        Environment.SetEnvironmentVariable("JWT_AUDIENCE", "integration-tests");
        Environment.SetEnvironmentVariable("CORS_URLS", "http://localhost");
        Environment.SetEnvironmentVariable("SEED_DATA", "false");
        Environment.SetEnvironmentVariable("EMAIL_ENABLED", "false");
        Environment.SetEnvironmentVariable("JOBS_ENABLED", "false");

        TemplateDotNetProject.Migrator.Program.Main([connectionString, "migrate"]);

        Factory = new TemplateDotNetProjectApplicationFactory(Email);

        await using var scope = Factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DbSeeder>().SeedAsync();
    }

    public async Task DisposeAsync()
    {
        if (Factory is not null)
        {
            await Factory.DisposeAsync();
        }

        if (_postgres is not null)
        {
            await _postgres.DisposeAsync();
        }
    }

    public HttpClient CreateClient() => Factory.CreateClient();
}

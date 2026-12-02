using System.Text;
using Hangfire;
using Hangfire.Dashboard;
using Scalar.AspNetCore;
using TemplateDotNetProject.Configuration;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Domain.Models;
using TemplateDotNetProject.Features.Common;
using TemplateDotNetProject.Features.Users;
using TemplateDotNetProject.Infrastructure.Jobs;
using TemplateDotNetProject.Infrastructure.Middlewares;
using TemplateDotNetProject.Infrastructure.Services;
using TemplateDotNetProject.Infrastructure.Services.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddMainConfiguration();

var jwtSettings = builder.Configuration
    .GetSection("JWTAuth")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWTAuth configuration is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.JwtKey) ||
    Encoding.UTF8.GetByteCount(jwtSettings.JwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT_KEY is missing or shorter than 32 bytes. Generate one with: openssl rand -base64 48");
}

if (string.IsNullOrWhiteSpace(jwtSettings.JwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtSettings.JwtAudience))
{
    throw new InvalidOperationException("JWT_ISSUER and JWT_AUDIENCE must be configured.");
}

builder.Services.AddSingleton(jwtSettings);
builder.Services.AddHttpContextAccessor();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "SQL_CONN is missing. Set it in .env or the environment before starting the API.");
}

var corsPolicy = builder.Services.AddCorsPolicy(
    builder.Configuration,
    builder.Environment.IsDevelopment());

builder.Services.AddPersistence(connectionString);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddJwtAuthentication(jwtSettings);
builder.Services.AddCommonFeatures();
builder.Services.AddApiDocumentation();

var app = builder.Build();

app.UseGlobalExceptionHandling();
app.UseRequestLogging();
app.UseCors(corsPolicy);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (app.Configuration.GetValue<bool>("Seed:Enabled"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<DbSeeder>().SeedAsync();
}
else
{
    // The permission catalogue is code-defined. Keep the database in step even
    // when the administrator seeder is disabled.
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider
        .GetRequiredService<IPermissionsSynchronizer>()
        .Synchronize(CancellationToken.None);
}

app.UseAuthentication();
app.UseAuthorization();

app.MapHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireDashboardAuthorizationFilter(jwtSettings)]
});

app.MapUsersEndpoints();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .AllowAnonymous()
    .WithTags("Health");

if (app.Configuration.GetValue("Jobs:Enabled", true))
{
    var cleanupMinutes = Math.Max(
        1,
        app.Configuration.GetValue("Jobs:TokenCleanupMinutes", 60));

    var cleanupCron = cleanupMinutes < 60
        ? Cron.MinuteInterval(cleanupMinutes)
        : cleanupMinutes < 1440
            ? Cron.HourInterval(Math.Max(1, cleanupMinutes / 60))
            : Cron.DayInterval(Math.Clamp(cleanupMinutes / 1440, 1, 31));

    using var scope = app.Services.CreateScope();
    var recurringJobs = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    recurringJobs.AddOrUpdate<TokenCleanupJob>(
        "token-cleanup",
        job => job.ExecuteAsync(),
        cleanupCron,
        new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

    BackgroundJob.Enqueue<TokenCleanupJob>(job => job.ExecuteAsync());
}

app.Run();

public partial class Program;

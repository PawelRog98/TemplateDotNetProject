using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using TemplateDotNetProject.Domain.Models;
using TemplateDotNetProject.Domain.Permissions;
using TemplateDotNetProject.Infrastructure.Services.Authorization;
using TemplateDotNetProject.Shared.Response;

namespace TemplateDotNetProject.Configuration;

public static class ServiceCollectionExtensions
{
    private const string CorsPolicyName = "TemplateDotNetProjectCors";

    public static string AddCorsPolicy(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isDevelopment)
    {
        var origins = configuration.GetSection("CORS:CorsUrls").Get<string[]>() ?? [];

        if (origins.Length == 0)
        {
            if (!isDevelopment)
            {
                throw new InvalidOperationException(
                    "CORS_URLS must contain at least one origin outside Development.");
            }

            origins = ["http://localhost:5173"];
        }

        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicyName, policy =>
            {
                policy.WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return CorsPolicyName;
    }

    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        JwtSettings jwtSettings)
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.JwtIssuer,
                    ValidAudience = jwtSettings.JwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.JwtKey)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.NameIdentifier,
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        var response = new ErrorResponse("Unauthorized access");
                        await context.Response.WriteAsync(JsonSerializer.Serialize(
                            response,
                            new JsonSerializerOptions(JsonSerializerDefaults.Web)));
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";

                        var response = new ErrorResponse("Forbidden access");
                        await context.Response.WriteAsync(JsonSerializer.Serialize(
                            response,
                            new JsonSerializerOptions(JsonSerializerDefaults.Web)));
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            foreach (var permission in Permissions.All)
            {
                options.AddPolicy(permission, policy =>
                    policy.Requirements.Add(new PermissionRequirement(permission)));
            }
        });

        return services;
    }

    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "TemplateDotNetProject API",
                    Version = "v1",
                    Description = "Universal authentication and authorization template API."
                };

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??=
                    new Dictionary<string, IOpenApiSecurityScheme>();

                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Paste the access token returned by /api/users/login."
                };

                return Task.CompletedTask;
            });
        });

        return services;
    }
}

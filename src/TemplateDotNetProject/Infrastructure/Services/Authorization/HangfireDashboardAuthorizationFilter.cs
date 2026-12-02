using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Hangfire.Dashboard;
using Microsoft.IdentityModel.Tokens;
using TemplateDotNetProject.Domain.Enums;
using TemplateDotNetProject.Domain.Models;

namespace TemplateDotNetProject.Infrastructure.Services.Authorization;

/// <summary>
/// Restricts the Hangfire dashboard to users in the Administrator role.
/// A JWT can be supplied through the Authorization header (API clients), the
/// access_token query parameter, or the HttpOnly cookie set after the first
/// query-string visit so normal dashboard navigation keeps working.
/// </summary>
public sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    private const string CookieName = "hangfire_token";
    private const string QueryParameter = "access_token";

    private readonly JwtSettings _settings;

    public HangfireDashboardAuthorizationFilter(JwtSettings settings)
    {
        _settings = settings;
    }

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        if (IsAdministrator(httpContext.User))
        {
            return true;
        }

        var token = GetToken(httpContext);
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var principal = ValidateToken(token);
        if (principal is null || !IsAdministrator(principal))
        {
            return false;
        }

        if (httpContext.Request.Query.ContainsKey(QueryParameter))
        {
            httpContext.Response.Cookies.Append(
                CookieName,
                token,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = httpContext.Request.IsHttps,
                    SameSite = SameSiteMode.Strict,
                    Expires = GetExpiration(principal)
                });
        }

        return true;
    }

    private static bool IsAdministrator(ClaimsPrincipal principal) =>
        principal.Identity?.IsAuthenticated == true &&
        principal.IsInRole(RoleNames.Administrator);

    private static string? GetToken(HttpContext httpContext)
    {
        var header = httpContext.Request.Headers.Authorization.ToString();
        if (header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return header["Bearer ".Length..].Trim();
        }

        if (httpContext.Request.Cookies.TryGetValue(CookieName, out var cookieToken))
        {
            return cookieToken;
        }

        return httpContext.Request.Query[QueryParameter].FirstOrDefault();
    }

    private static DateTimeOffset? GetExpiration(ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;
        return long.TryParse(value, out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : null;
    }

    private ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
            return new JwtSecurityTokenHandler().ValidateToken(
                token,
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _settings.JwtIssuer,
                    ValidAudience = _settings.JwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_settings.JwtKey)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.NameIdentifier,
                    RoleClaimType = ClaimTypes.Role
                },
                out _);
        }
        catch (Exception exception)
            when (exception is SecurityTokenException or ArgumentException)
        {
            return null;
        }
    }
}

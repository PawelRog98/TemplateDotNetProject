using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Entities;
using TemplateDotNetProject.Features.Users.Login;
using TemplateDotNetProject.Features.Users.Register;
using TemplateDotNetProject.IntegrationTests.Fixtures;
using Xunit;

namespace TemplateDotNetProject.IntegrationTests;

public class AuthFlowTests : IClassFixture<IntegrationTestFixture>
{
    private const string Password = "Password-123!";

    private readonly IntegrationTestFixture _fixture;

    public AuthFlowTests(IntegrationTestFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Health_and_openapi_endpoints_are_available()
    {
        Skip.IfNot(_fixture.Available, _fixture.SkipReason);

        var client = _fixture.CreateClient();

        var health = await client.GetAsync("/health");
        health.StatusCode.Should().Be(HttpStatusCode.OK);

        var openapi = await client.GetAsync("/openapi/v1.json");
        openapi.StatusCode.Should().Be(HttpStatusCode.OK);

        var document = await openapi.Content.ReadAsStringAsync();
        document.Should().Contain("TemplateDotNetProject API");
    }

    [SkippableFact]
    public async Task Register_verify_login_refresh_logout_works()
    {
        Skip.IfNot(_fixture.Available, _fixture.SkipReason);

        var (client, _, tokens) = await CreateVerifiedUserAsync();

        var me = await client.GetAsync("api/users/me");
        me.StatusCode.Should().Be(HttpStatusCode.OK);

        var refreshed = await client.PostAsJsonAsync("api/users/refresh", new
        {
            refreshToken = tokens.RefreshToken
        });
        refreshed.StatusCode.Should().Be(HttpStatusCode.OK);

        var logout = await client.PostAsync("api/users/logout", null);
        logout.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [SkippableFact]
    public async Task New_user_has_user_role_and_no_permissions()
    {
        Skip.IfNot(_fixture.Available, _fixture.SkipReason);

        var (client, _, _) = await CreateVerifiedUserAsync();

        var me = await client.GetFromJsonAsync<Envelope<Profile>>("api/users/me");
        me!.Data!.RoleName.Should().Be("User");

        var permissions = await client.GetFromJsonAsync<Envelope<PermissionsDto>>(
            "api/users/permissions");

        permissions!.Data!.Permissions.Should().BeEmpty();
    }

    [SkippableFact]
    public async Task Extra_permission_is_expanded_to_its_implied_permission()
    {
        Skip.IfNot(_fixture.Available, _fixture.SkipReason);

        var (client, email, _) = await CreateVerifiedUserAsync();

        await using (var scope = _fixture.Factory.Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = await context.Users.SingleAsync(x => x.Email == email);
            var permission = await context.Permissions
                .SingleAsync(x => x.Code == "users.manage");

            context.UserPermissions.Add(new UserPermission
            {
                UserId = user.Id,
                PermissionId = permission.Id
            });

            await context.SaveChangesAsync();
        }

        var permissions = await client.GetFromJsonAsync<Envelope<PermissionsDto>>(
            "api/users/permissions");

        permissions!.Data!.Permissions.Should().Contain("users.manage");
        permissions.Data.Permissions.Should().Contain("users.view");
    }

    [SkippableFact]
    public async Task Profile_can_be_updated()
    {
        Skip.IfNot(_fixture.Available, _fixture.SkipReason);

        var (client, _, _) = await CreateVerifiedUserAsync();

        var update = await client.PutAsJsonAsync("api/users/me", new
        {
            publicNick = $"nick-{Guid.NewGuid():N}"[..12],
            firstName = "Updated",
            lastName = "Person"
        });

        update.StatusCode.Should().Be(HttpStatusCode.OK);

        var me = await client.GetFromJsonAsync<Envelope<Profile>>("api/users/me");
        me!.Data!.FirstName.Should().Be("Updated");
        me.Data.LastName.Should().Be("Person");
    }

    [SkippableFact]
    public async Task Login_before_verification_is_rejected()
    {
        Skip.IfNot(_fixture.Available, _fixture.SkipReason);

        var email = $"unverified-{Guid.NewGuid():N}@example.com";

        var register = await _fixture.CreateClient().PostAsJsonAsync(
            "api/users/register",
            new RegisterRequest(email, Password, Password, $"u{Guid.NewGuid():N}"[..10], "Unverified", "User"));

        register.StatusCode.Should().Be(HttpStatusCode.Created);

        var login = await _fixture.CreateClient().PostAsJsonAsync(
            "api/users/login",
            new { email, password = Password });

        login.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [SkippableFact]
    public async Task Reusing_a_rotated_refresh_token_revokes_the_whole_family()
    {
        Skip.IfNot(_fixture.Available, _fixture.SkipReason);

        var (client, _, tokens) = await CreateVerifiedUserAsync();

        var rotated = await client.PostAsJsonAsync("api/users/refresh", new
        {
            refreshToken = tokens.RefreshToken
        });

        rotated.StatusCode.Should().Be(HttpStatusCode.OK);
        var rotatedTokens = (await rotated.Content.ReadFromJsonAsync<Envelope<AuthTokenDto>>())!
            .Data!;

        // Reusing the old token is treated as theft.
        var reuse = await client.PostAsJsonAsync("api/users/refresh", new
        {
            refreshToken = tokens.RefreshToken
        });

        reuse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // All sessions are revoked, including the freshly rotated token.
        var afterReuse = await client.PostAsJsonAsync("api/users/refresh", new
        {
            refreshToken = rotatedTokens.RefreshToken
        });

        afterReuse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task<(HttpClient Client, string Email, AuthTokenDto Tokens)>
        CreateVerifiedUserAsync()
    {
        var client = _fixture.CreateClient();
        var email = $"user-{Guid.NewGuid():N}@example.com";
        var nick = $"u{Guid.NewGuid():N}"[..10];

        var register = await client.PostAsJsonAsync("api/users/register", new RegisterRequest(
            email, Password, Password, nick, "Test", "User"));

        register.StatusCode.Should().Be(HttpStatusCode.Created);

        var code = _fixture.Email.LastVerificationCode();
        code.Should().NotBeNull();

        var activate = await client.PostAsJsonAsync("api/users/activate-account", new
        {
            email,
            code
        });

        activate.StatusCode.Should().Be(HttpStatusCode.OK);

        var login = await client.PostAsJsonAsync("api/users/login", new { email, password = Password });
        login.StatusCode.Should().Be(HttpStatusCode.OK);

        var tokens = (await login.Content.ReadFromJsonAsync<Envelope<AuthTokenDto>>())!.Data!;

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        return (client, email, tokens);
    }

    private sealed class Envelope<T>
    {
        public T? Data { get; set; }
    }

    private sealed class Profile
    {
        public string RoleName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    private sealed class PermissionsDto
    {
        public List<string> Permissions { get; set; } = [];
    }
}

using MediatR;
using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Features.Users.ActivateAccount;
using TemplateDotNetProject.Features.Users.CreateNewVerificationToken;
using TemplateDotNetProject.Features.Users.GetMe;
using TemplateDotNetProject.Features.Users.GetPermissions;
using TemplateDotNetProject.Features.Users.Login;
using TemplateDotNetProject.Features.Users.Logout;
using TemplateDotNetProject.Features.Users.Refresh;
using TemplateDotNetProject.Features.Users.Register;
using TemplateDotNetProject.Features.Users.UpdateMe;
using TemplateDotNetProject.Shared.Response;

namespace TemplateDotNetProject.Features.Users;

public static class Endpoints
{
    public static void MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/users").WithTags("Users");

        group.MapPost("register", async (
            RegisterRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new Register.Command(request), cancellationToken);
            return ApiResponse.Created(result);
        })
        .AllowAnonymous()
        .Produces<Response<RegisterResult>>(StatusCodes.Status201Created)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPost("login", async (
            LoginRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new Login.Command(request), cancellationToken);
            return ApiResponse.Ok(result);
        })
        .AllowAnonymous()
        .Produces<Response<AuthTokenDto>>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        group.MapPost("refresh", async (
            RefreshRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new Refresh.Command(request), cancellationToken);
            return ApiResponse.Ok(result);
        })
        .AllowAnonymous()
        .Produces<Response<AuthTokenDto>>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        group.MapPost("logout", async (
            ICurrentUser currentUser,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(
                new Logout.Command(currentUser.RequireUserId()),
                cancellationToken);
            return ApiResponse.NoContent();
        })
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        group.MapPost("activate-account", async (
            ActivateAccountRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new ActivateAccount.Command(request), cancellationToken);
            return ApiResponse.Ok("Account activated.");
        })
        .AllowAnonymous()
        .Produces<Response<string>>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        group.MapPost("create-verification-token", async (
            CreateNewVerificationTokenRequest request,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(
                new CreateNewVerificationToken.Command(request),
                cancellationToken);

            return ApiResponse.Ok(
                "If the account exists and is not verified, a new code was sent.");
        })
        .AllowAnonymous()
        .Produces<Response<string>>(StatusCodes.Status200OK);

        group.MapGet("me", async (
            ICurrentUser currentUser,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new GetMeQuery(currentUser.RequireUserId()),
                cancellationToken);

            return ApiResponse.Ok(result);
        })
        .RequireAuthorization()
        .Produces<Response<UserProfileDto>>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized);

        group.MapPut("me", async (
            UpdateMeRequest request,
            ICurrentUser currentUser,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(
                new UpdateMe.Command(request, currentUser.RequireUserId()),
                cancellationToken);

            return ApiResponse.Ok("Profile updated.");
        })
        .RequireAuthorization()
        .Produces<Response<string>>(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapGet("permissions", async (
            ICurrentUser currentUser,
            IMediator mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(
                new GetPermissionsQuery(currentUser.RequireUserId()),
                cancellationToken);

            return ApiResponse.Ok(result);
        })
        .RequireAuthorization()
        .Produces<Response<UserPermissionsDto>>(StatusCodes.Status200OK);
    }
}

using MediatR;
using TemplateDotNetProject.Domain.Interfaces;
using TemplateDotNetProject.Features.Users.Login;

namespace TemplateDotNetProject.Features.Users.Refresh;

public record RefreshRequest(string RefreshToken);

public record Command(RefreshRequest Refresh) : IRequest<AuthTokenDto>;

public class Handler : IRequestHandler<Command, AuthTokenDto>
{
    private readonly IAuthService _authService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public Handler(IAuthService authService, IHttpContextAccessor httpContextAccessor)
    {
        _authService = authService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthTokenDto> Handle(
        Command command,
        CancellationToken cancellationToken)
    {
        var http = _httpContextAccessor.HttpContext;

        var tokens = await _authService.RefreshAsync(
            command.Refresh.RefreshToken,
            http?.Connection.RemoteIpAddress?.ToString(),
            http?.Request.Headers.UserAgent.ToString(),
            cancellationToken);

        return new AuthTokenDto
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshToken,
            AccessTokenExpiresAtUtc = tokens.AccessTokenExpiresAtUtc,
            UserNick = tokens.UserNick,
            UserId = tokens.UserPublicId.ToString()
        };
    }
}

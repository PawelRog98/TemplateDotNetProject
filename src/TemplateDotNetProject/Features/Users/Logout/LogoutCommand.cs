using MediatR;
using TemplateDotNetProject.Domain.Interfaces;

namespace TemplateDotNetProject.Features.Users.Logout;

public record Command(long UserId) : IRequest<Unit>;

public class Handler : IRequestHandler<Command, Unit>
{
    private readonly IAuthService _authService;

    public Handler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<Unit> Handle(Command command, CancellationToken cancellationToken)
    {
        await _authService.RevokeAllAsync(command.UserId, cancellationToken);
        return Unit.Value;
    }
}

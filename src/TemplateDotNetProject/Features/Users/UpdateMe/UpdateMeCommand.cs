using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Exceptions;

namespace TemplateDotNetProject.Features.Users.UpdateMe;

public record UpdateMeRequest(string PublicNick, string FirstName, string LastName);

public record Command(UpdateMeRequest Request, long UserId) : IRequest<Unit>;

public class Handler : IRequestHandler<Command, Unit>
{
    private readonly AppDbContext _context;
    private readonly TimeProvider _time;

    public Handler(AppDbContext context, TimeProvider time)
    {
        _context = context;
        _time = time;
    }

    public async Task<Unit> Handle(
        Command command,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .SingleOrDefaultAsync(x => x.Id == command.UserId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var nick = command.Request.PublicNick.Trim();

        var nickTaken = await _context.Users
            .AnyAsync(x => x.PublicNick == nick && x.Id != command.UserId, cancellationToken);

        if (nickTaken)
        {
            throw new BadRequestException("This public nick is already taken.");
        }

        user.PublicNick = nick;
        user.FirstName = command.Request.FirstName.Trim();
        user.LastName = command.Request.LastName.Trim();
        user.ModifiedAtUtc = _time.GetUtcNow().UtcDateTime;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Request.PublicNick)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(100);

        RuleFor(x => x.Request.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.LastName).NotEmpty().MaximumLength(100);
    }
}

using MediatR;
using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Data;
using TemplateDotNetProject.Domain.Exceptions;

namespace TemplateDotNetProject.Features.Users.GetMe;

public record GetMeQuery(long UserId) : IRequest<UserProfileDto>;

public class UserProfileDto
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PublicNick { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsEmailConfirmed { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class Handler : IRequestHandler<GetMeQuery, UserProfileDto>
{
    private readonly AppDbContext _context;

    public Handler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfileDto> Handle(
        GetMeQuery query,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .SingleOrDefaultAsync(x => x.Id == query.UserId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        return new UserProfileDto
        {
            UserId = user.PublicId,
            Email = user.Email,
            PublicNick = user.PublicNick,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsEmailConfirmed = user.IsEmailConfirmed,
            RoleName = user.Role.Name,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }
}

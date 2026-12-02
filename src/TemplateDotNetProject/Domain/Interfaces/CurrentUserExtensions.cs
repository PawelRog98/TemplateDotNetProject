using TemplateDotNetProject.Domain.Exceptions;

namespace TemplateDotNetProject.Domain.Interfaces;

public static class CurrentUserExtensions
{
    public static long RequireUserId(this ICurrentUser currentUser)
        => currentUser.UserId
           ?? throw new BadAuthenticationException("Authentication is required.");
}

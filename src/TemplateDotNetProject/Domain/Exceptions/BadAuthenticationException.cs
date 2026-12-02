namespace TemplateDotNetProject.Domain.Exceptions;

public sealed class BadAuthenticationException : MainHttpException
{
    public BadAuthenticationException(string message)
        : base(message, StatusCodes.Status401Unauthorized)
    {
    }
}

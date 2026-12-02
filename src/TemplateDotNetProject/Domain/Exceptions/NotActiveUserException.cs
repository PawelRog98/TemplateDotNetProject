namespace TemplateDotNetProject.Domain.Exceptions;

public sealed class NotActiveUserException : Exception
{
    public NotActiveUserException()
        : base("Email is not verified. Verify your email before signing in.")
    {
    }
}

namespace TemplateDotNetProject.Domain.Exceptions;

public abstract class MainHttpException : Exception
{
    public int StatusCode { get; }

    protected MainHttpException(string? message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}

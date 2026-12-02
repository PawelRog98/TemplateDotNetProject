namespace TemplateDotNetProject.Shared.Response;

public class ErrorResponse : Response<object>
{
    public ErrorResponse(string message, string[]? errors = null)
    {
        Success = false;
        Message = message;
        Errors = errors;
    }
}

namespace TemplateDotNetProject.Shared.Response;

/// <summary>
/// Consistent JSON envelope: { success, data, message, errors, metaData }.
/// Implemented with IResult so it works directly in Minimal APIs.
/// </summary>
public static class ApiResponse
{
    public static IResult Ok<T>(
        T? data,
        string message = "Request succeeded",
        object? metaData = null)
        => Results.Json(new Response<T>
        {
            Data = data,
            Success = true,
            Message = message,
            MetaData = metaData
        });

    public static IResult Ok(string message = "Request succeeded")
        => Ok<object>(null, message);

    public static IResult Created<T>(T data, string message = "Created")
        => Results.Json(new Response<T>
        {
            Data = data,
            Success = true,
            Message = message
        }, statusCode: StatusCodes.Status201Created);

    public static IResult NoContent() => Results.NoContent();

    public static IResult BadRequest(string message = "Bad request", string[]? errors = null)
        => Results.Json(new ErrorResponse(message, errors), statusCode: StatusCodes.Status400BadRequest);

    public static IResult Unauthorized(string message = "Unauthorized")
        => Results.Json(new ErrorResponse(message), statusCode: StatusCodes.Status401Unauthorized);

    public static IResult Forbidden(string message = "Forbidden")
        => Results.Json(new ErrorResponse(message), statusCode: StatusCodes.Status403Forbidden);

    public static IResult NotFound(string message = "Not found")
        => Results.Json(new ErrorResponse(message), statusCode: StatusCodes.Status404NotFound);

    public static IResult InternalServerError(string message = "Internal server error")
        => Results.Json(new ErrorResponse(message), statusCode: StatusCodes.Status500InternalServerError);
}

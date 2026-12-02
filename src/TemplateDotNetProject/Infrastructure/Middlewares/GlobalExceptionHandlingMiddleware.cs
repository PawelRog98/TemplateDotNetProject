using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TemplateDotNetProject.Domain.Exceptions;
using TemplateDotNetProject.Shared.Response;

namespace TemplateDotNetProject.Infrastructure.Middlewares;

public class GlobalExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await HandleAsync(context, exception);
        }
    }

    private static Task HandleAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        ErrorResponse response;

        switch (exception)
        {
            case MainHttpException httpException:
                context.Response.StatusCode = httpException.StatusCode;
                response = new ErrorResponse(httpException.Message);
                break;

            case ValidationException validationException:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                response = new ErrorResponse(
                    "Validation failed",
                    validationException.Errors.Select(x => x.ErrorMessage).ToArray());
                break;

            case NotActiveUserException notActive:
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                response = new ErrorResponse(notActive.Message);
                break;

            case BadHttpRequestException badRequest:
                context.Response.StatusCode = badRequest.StatusCode;
                response = new ErrorResponse("The request body is invalid.");
                break;

            case DbUpdateException:
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                response = new ErrorResponse(
                    "The request conflicts with existing data. Please try again.");
                break;

            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                response = new ErrorResponse(
                    "An unexpected error occurred. Please try again later.");
                break;
        }

        return context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }
}

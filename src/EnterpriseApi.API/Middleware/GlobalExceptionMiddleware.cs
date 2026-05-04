using System.Net;
using System.Text.Json;
using FluentValidation;

namespace EnterpriseApi.API.Middleware;

/// <summary>
/// Global exception middleware that handles all unhandled exceptions.
/// </summary>
public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    /// <summary>Invokes the middleware and catches unhandled exceptions.</summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        var statusCode = exception switch
        {
            ValidationException => (int)HttpStatusCode.BadRequest,
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            InvalidOperationException => (int)HttpStatusCode.UnprocessableEntity,
            _ => (int)HttpStatusCode.InternalServerError
        };

        response.StatusCode = statusCode;

        var message = exception switch
        {
            ValidationException => "Validation failed.",
            KeyNotFoundException => exception.Message,
            UnauthorizedAccessException => "Unauthorized access.",
            InvalidOperationException => exception.Message,
            _ => "An unexpected error occurred."
        };

        var result = new
        {
            statusCode = response.StatusCode,
            message = message,
            traceId = context.TraceIdentifier
        };

        logger.LogError(exception, "Exception handled: {Message}", exception.Message);

        await response.WriteAsync(JsonSerializer.Serialize(result));
    }
}

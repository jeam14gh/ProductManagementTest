using Microsoft.AspNetCore.Mvc;
using ProductManagementTest.Exceptions;
using System.Text.Json;

namespace ProductManagementTest.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("Request was cancelled: {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Response.StatusCode = 499;
        }
        catch (DataAccessException exception)
        {
            logger.LogError(exception, "Database error while processing {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteProblemDetailsAsync(context, StatusCodes.Status500InternalServerError,
                "Database operation failed.");
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "External API error while processing {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteProblemDetailsAsync(context, StatusCodes.Status503ServiceUnavailable,
                "An external service is temporarily unavailable.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteProblemDetailsAsync(context, StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.");
        }
    }

    private static async Task WriteProblemDetailsAsync(HttpContext context, int statusCode, string detail)
    {
        if (context.Response.HasStarted) return;

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode == 503 ? "Service Unavailable" : "Request failed",
            Detail = detail,
            Instance = context.Request.Path
        };


        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}

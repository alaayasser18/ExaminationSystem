using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ExaminationSystem.API.Middleware;

/// <summary>
/// Catches unhandled exceptions across the HTTP pipeline and returns a safe RFC 7807 ProblemDetails response.
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Client disconnected or cancelled the request; no error response body needed.
            context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
        }
        catch (SqlException ex)
        {
            // Log SQL error number without exposing connection strings, credentials, or SQL text to the client.
            _logger.LogError(ex, "Database error (SQL Error {ErrorNumber}) while processing {Method} {Path}.",
                ex.Number, context.Request.Method, context.Request.Path);

            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Database Error",
                "A database error occurred while processing your request.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while processing {Method} {Path}.",
                context.Request.Method, context.Request.Path);

            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred while processing your request.");
        }
    }

    private static async Task WriteProblemDetailsAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problem);
    }
}

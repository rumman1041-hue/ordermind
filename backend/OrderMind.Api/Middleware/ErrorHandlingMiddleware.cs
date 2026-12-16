using OrderMind.Core.Dtos;
using OrderMind.Core.Exceptions;

namespace OrderMind.Api.Middleware;

/// <summary>
/// Catches every error and answers in the shared format: { "error": "message", "details": {} }.
/// AppException -> its own status code (400, 401, 403, 404, 409). Anything else -> 500 with a safe message
/// (the real error goes to the server log only, never to the app).
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
        catch (AppException ex)
        {
            await WriteAsync(context, ex.StatusCode, ex.Message, ex.Details);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteAsync(context, StatusCodes.Status500InternalServerError, "Something went wrong on the server.", null);
        }
    }

    /// <summary>Also used by the JWT events so 401 and 403 have the same JSON shape.</summary>
    public static Task WriteAsync(HttpContext context, int statusCode, string message, Dictionary<string, string[]>? details)
    {
        if (context.Response.HasStarted)
        {
            return Task.CompletedTask;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(new ErrorResponse
        {
            Error = message,
            Details = details ?? new Dictionary<string, string[]>()
        });
    }
}

// File: backend/OrderMind.Api/Common/ErrorHandlingMiddleware.cs
// Owner: Mehreen
// Catches exceptions from any controller and returns the project's error format:
//   {"error": "message", "details": {}}
// so the phone app always gets the same shape, whatever went wrong.

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;

namespace OrderMind.Api.Common;

public class ErrorHandlingMiddleware
{
    private static readonly IReadOnlyDictionary<string, string[]> NoDetails = new Dictionary<string, string[]>();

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
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            (int status, string message, IReadOnlyDictionary<string, string[]> details) = ex switch
            {
                ValidationFailedException v => (400, v.Message, v.Details),
                NotFoundException n => (404, n.Message, NoDetails),
                ConflictException c => (409, c.Message, NoDetails),
                DbUpdateConcurrencyException => (409, "This record was changed by someone else. Reload and try again.", NoDetails),
                _ => (500, "Something went wrong on the server.", NoDetails)
            };

            if (status == 500)
                _logger.LogError(ex, "Unhandled error");   // full error goes to the console, not to the phone

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ErrorResponse(message, details));
        }
    }
}

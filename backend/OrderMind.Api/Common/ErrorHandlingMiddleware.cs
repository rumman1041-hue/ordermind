// File: backend/OrderMind.Api/Common/ErrorHandlingMiddleware.cs
// Owner: Mehreen
// Catches exceptions from any controller and returns the project's error format:
//   {"error": "message", "details": {}}
// so the phone app always gets the same shape, whatever went wrong.
// UPDATED in Sprint 3: InsufficientStockException -> 409 with one line per short product.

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
                InsufficientStockException s => (409, s.Message, ShortageDetails(s)),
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

    // { "12": ["Atta 20kg: requested 5, only 3 in stock."] }   (key = product id)
    private static IReadOnlyDictionary<string, string[]> ShortageDetails(InsufficientStockException ex)
    {
        var details = new Dictionary<string, string[]>();
        foreach (StockShortage s in ex.Shortages)
        {
            details[s.ProductId.ToString()] = new[]
            {
                $"{s.ProductName}: requested {s.Requested}, only {s.Available} in stock."
            };
        }
        return details;
    }
}

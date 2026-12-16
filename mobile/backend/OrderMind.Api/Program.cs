using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAiOrderModule(builder.Configuration);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok("OK"));

app.MapPost("/api/ai/parse-order", async (
    ParseOrderRequest request,
    IAiOrderService aiOrderService,
    CancellationToken cancellationToken) =>
{
    var result = await aiOrderService.ParseOrderAsync(request.OrderText, cancellationToken);
    return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
});

app.Run();

public sealed record ParseOrderRequest(string OrderText);
// File: backend/OrderMind.Api/Controllers/DevInventoryController.cs
// Owner: Mehreen
// TEMPORARY test endpoints, so Deduct/Return can be tried in Swagger before Abeera's
// Orders module exists. They only work while running in Development (dotnet run on your
// laptop) and return 404 anywhere else. Delete this file once real orders call
// IInventoryService.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

public record DevOrderStockRequest(int OrderId, OrderStockItem[]? Items);

[ApiController]
[Route("api/dev/inventory")]
public class DevInventoryController : ControllerBase
{
    private readonly IInventoryService _inventory;
    private readonly IWebHostEnvironment _environment;

    public DevInventoryController(IInventoryService inventory, IWebHostEnvironment environment)
    {
        _inventory = inventory;
        _environment = environment;
    }

    // POST /api/dev/inventory/deduct   (pretend an order was confirmed)
    [HttpPost("deduct")]
    public async Task<IActionResult> Deduct([FromBody] DevOrderStockRequest request)
    {
        if (!_environment.IsDevelopment()) return NotFound();
        await _inventory.DeductAsync(request.OrderId, request.Items ?? Array.Empty<OrderStockItem>());
        return Ok(new { message = $"Stock deducted for order {request.OrderId}." });
    }

    // POST /api/dev/inventory/return   (pretend the order was cancelled)
    [HttpPost("return")]
    public async Task<IActionResult> Return([FromBody] DevOrderStockRequest request)
    {
        if (!_environment.IsDevelopment()) return NotFound();
        await _inventory.ReturnAsync(request.OrderId, request.Items ?? Array.Empty<OrderStockItem>());
        return Ok(new { message = $"Stock returned for order {request.OrderId}." });
    }
}

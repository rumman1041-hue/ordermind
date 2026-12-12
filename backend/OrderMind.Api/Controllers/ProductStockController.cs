// File: backend/OrderMind.Api/Controllers/ProductStockController.cs
// Owner: Mehreen
// Kept separate from ProductsController so each file has one job.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.DTOs.Stock;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/products/{id:int}/stock")]
public class ProductStockController : ControllerBase
{
    private readonly IStockService _stock;

    public ProductStockController(IStockService stock)
    {
        _stock = stock;
    }

    // POST /api/products/5/stock   { "type": "in", "quantity": 10, "note": "From Al-Noor Traders" }
    //   200 = done, 400 = bad input, 404 = no such product, 409 = not enough stock
    [HttpPost]
    public async Task<ActionResult<StockChangeResultDto>> Change(int id, [FromBody] StockChangeRequest request)
    {
        return Ok(await _stock.ChangeStockAsync(id, request));
    }
}

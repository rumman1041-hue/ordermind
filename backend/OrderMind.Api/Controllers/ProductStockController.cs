// File: backend/OrderMind.Api/Controllers/ProductStockController.cs
// Owner: Mehreen
// Kept separate from ProductsController so each file has one job.
// UPDATED in Sprint 5: /// comments + response types for Swagger.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Stock;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

/// <summary>Stock in, stock out and count for one product.</summary>
[ApiController]
[Route("api/products/{id:int}/stock")]
[Produces("application/json")]
public class ProductStockController : ControllerBase
{
    private readonly IStockService _stock;

    public ProductStockController(IStockService stock)
    {
        _stock = stock;
    }

    /// <summary>Change a product's stock and record it in the stock history.</summary>
    /// <remarks>
    /// The stock change and its history row are saved in one transaction: both or neither.
    ///
    /// type = "in": goods arrived, stock goes up by quantity.
    /// type = "out": damaged or used (not for orders), stock goes down by quantity.
    /// type = "adjust": shelf counted, stock becomes exactly quantity.
    ///
    /// Sample requests:
    ///
    ///     POST /api/products/2/stock
    ///     { "type": "in", "quantity": 10, "note": "From Al-Noor Traders" }
    ///
    ///     POST /api/products/3/stock
    ///     { "type": "adjust", "quantity": 11, "note": "1 tin leaking" }
    ///
    /// </remarks>
    /// <response code="200">New stock, low-stock flag and the history row written.</response>
    /// <response code="400">Invalid type or quantity, or a count equal to the current stock.</response>
    /// <response code="404">No active product with this id in your business.</response>
    /// <response code="409">Not enough stock to take out, or someone else changed the product at the same moment.</response>
    [HttpPost]
    [ProducesResponseType(typeof(StockChangeResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StockChangeResultDto>> Change(int id, [FromBody] StockChangeRequest request)
    {
        return Ok(await _stock.ChangeStockAsync(id, request));
    }
}

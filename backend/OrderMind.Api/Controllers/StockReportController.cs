// File: backend/OrderMind.Api/Controllers/StockReportController.cs
// Owner: Mehreen
// UPDATED in Sprint 5: /// comments + response types for Swagger.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Stock;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

/// <summary>Low-stock list and stock history.</summary>
[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class StockReportController : ControllerBase
{
    private readonly IStockReportService _reports;

    public StockReportController(IStockReportService reports)
    {
        _reports = reports;
    }

    /// <summary>Products at or below their minimum stock, most short first.</summary>
    /// <remarks>
    /// Ordered by StockQty minus MinStock (most negative first), then by name.
    /// Built with a min-heap: only the items for the requested page are taken out.
    /// shortfall = how many to buy just to reach the minimum.
    ///
    /// Sample request:
    ///
    ///     GET /api/products/low-stock?page=1&amp;pageSize=20
    ///
    /// </remarks>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Items per page, 1 to 100.</param>
    /// <response code="200">One page of low-stock products, with the total count.</response>
    [HttpGet("low-stock")]
    [ProducesResponseType(typeof(PagedResult<LowStockItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<LowStockItemDto>>> LowStock(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _reports.GetLowStockAsync(page, pageSize));
    }

    /// <summary>Stock history of one product, newest first.</summary>
    /// <remarks>
    /// Includes deleted products, so their history stays readable.
    /// Each row's balanceAfter is the stock right after that change.
    ///
    /// Sample request:
    ///
    ///     GET /api/products/2/movements?page=1&amp;pageSize=20
    ///
    /// </remarks>
    /// <param name="id">Product id.</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Items per page, 1 to 100.</param>
    /// <response code="200">One page of stock movements, with the total count.</response>
    /// <response code="404">No product with this id in your business.</response>
    [HttpGet("{id:int}/movements")]
    [ProducesResponseType(typeof(PagedResult<StockMovementDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<StockMovementDto>>> Movements(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _reports.GetMovementsAsync(id, page, pageSize));
    }
}

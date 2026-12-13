// File: backend/OrderMind.Api/Controllers/StockReportController.cs
// Owner: Mehreen

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Stock;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/products")]
public class StockReportController : ControllerBase
{
    private readonly IStockReportService _reports;

    public StockReportController(IStockReportService reports)
    {
        _reports = reports;
    }

    // GET /api/products/low-stock?page=1&pageSize=20   (most short first)
    [HttpGet("low-stock")]
    public async Task<ActionResult<PagedResult<LowStockItemDto>>> LowStock(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _reports.GetLowStockAsync(page, pageSize));
    }

    // GET /api/products/5/movements?page=1&pageSize=20   (newest first)
    [HttpGet("{id:int}/movements")]
    public async Task<ActionResult<PagedResult<StockMovementDto>>> Movements(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _reports.GetMovementsAsync(id, page, pageSize));
    }
}

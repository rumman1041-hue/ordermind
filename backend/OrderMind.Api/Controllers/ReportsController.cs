using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Dtos.Reports;
using OrderMind.Core.Interfaces;

namespace OrderMind.Api.Controllers;

/// <summary>Dashboard data. Owner only (Staff have no access to reports).</summary>
[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Owner")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reports;

    public ReportsController(IReportService reports)
    {
        _reports = reports;
    }

    /// <summary>Sales, order counts, orders by status, today's sales and low-stock count. Dates are optional (default: last 30 days).</summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(SummaryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Summary([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        => Ok(await _reports.GetSummaryAsync(User.GetBusinessId(), from, to));

    /// <summary>Revenue per day for the last N days (default 30) with a 7-day moving average, oldest day first.</summary>
    [HttpGet("daily-sales")]
    [ProducesResponseType(typeof(List<DailySalesDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DailySales([FromQuery] int days = 30)
        => Ok(await _reports.GetDailySalesAsync(User.GetBusinessId(), days));

    /// <summary>Best-selling products by quantity. Default: top 5 of the last 30 days.</summary>
    [HttpGet("top-products")]
    [ProducesResponseType(typeof(List<TopProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> TopProducts([FromQuery] int limit = 5, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        => Ok(await _reports.GetTopProductsAsync(User.GetBusinessId(), limit, from, to));
}

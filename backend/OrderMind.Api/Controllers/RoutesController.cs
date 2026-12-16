using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Dtos.Areas;
using OrderMind.Core.Interfaces;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/routes")]
[Authorize]
public class RoutesController : ControllerBase
{
    private readonly IRouteService _routes;

    public RoutesController(IRouteService routes)
    {
        _routes = routes;
    }

    /// <summary>
    /// Order in which to visit the areas of today's Shipped orders, with the distance of each leg.
    /// startAreaId = where the delivery starts (default: the first area).
    /// </summary>
    [HttpGet("today")]
    [ProducesResponseType(typeof(DeliveryRouteDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Today([FromQuery] int? startAreaId = null)
        => Ok(await _routes.GetTodayRouteAsync(User.GetBusinessId(), startAreaId));
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Dtos.Areas;
using OrderMind.Core.Interfaces;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/areas")]
[Authorize]
public class AreasController : ControllerBase
{
    private readonly IAreaService _areas;

    public AreasController(IAreaService areas)
    {
        _areas = areas;
    }

    /// <summary>All areas and the roads between them (the graph). Any logged-in user.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(AreaGraphDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get() => Ok(await _areas.GetGraphAsync(User.GetBusinessId()));

    [Authorize(Roles = "Owner")]
    [HttpPost]
    [ProducesResponseType(typeof(AreaDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateArea(CreateAreaRequest request)
    {
        var created = await _areas.CreateAreaAsync(User.GetBusinessId(), request);
        return Created($"/api/areas/{created.Id}", created);
    }

    /// <summary>Adds a two-way road between two areas with its distance in km.</summary>
    [Authorize(Roles = "Owner")]
    [HttpPost("links")]
    [ProducesResponseType(typeof(AreaLinkDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateLink(CreateAreaLinkRequest request)
    {
        var created = await _areas.CreateLinkAsync(User.GetBusinessId(), request);
        return Created("/api/areas", created);
    }
}

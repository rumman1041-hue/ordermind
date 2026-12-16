using Microsoft.AspNetCore.Mvc;
using OrderMind.Infrastructure.Services;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class AutocompleteController(ProductAutocompleteService autocomplete) : ControllerBase
{
    [HttpGet("suggest")]
    public IActionResult Suggest([FromQuery] string? q, [FromQuery] int limit = 8)
    {
        IReadOnlyList<string> suggestions = autocomplete.Suggest(q, limit);
        return Ok(new { query = q ?? string.Empty, suggestions });
    }
}
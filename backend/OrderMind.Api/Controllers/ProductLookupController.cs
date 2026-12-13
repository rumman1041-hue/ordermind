// File: backend/OrderMind.Api/Controllers/ProductLookupController.cs
// Owner: Mehreen
// Lets you (and Momina) try IProductLookup in Swagger.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Products;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductLookupController : ControllerBase
{
    private readonly IProductLookup _lookup;

    public ProductLookupController(IProductLookup lookup)
    {
        _lookup = lookup;
    }

    // GET /api/products/lookup?name=sugar   -> 200 product, or 404
    [HttpGet("lookup")]
    public async Task<ActionResult<ProductDto>> Lookup([FromQuery] string? name)
    {
        ProductDto? product = await _lookup.FindExactAsync(name ?? "");
        if (product == null)
            throw new NotFoundException($"No product is called \"{name}\".");
        return Ok(product);
    }

    // GET /api/products/for-matching   -> every active product with aliases
    [HttpGet("for-matching")]
    public async Task<ActionResult<ProductDto[]>> ForMatching()
    {
        return Ok(await _lookup.GetAllForMatchingAsync());
    }
}

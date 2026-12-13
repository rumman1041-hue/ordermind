// File: backend/OrderMind.Api/Controllers/ProductLookupController.cs
// Owner: Mehreen
// Lets you (and Momina) try IProductLookup in Swagger.
// UPDATED in Sprint 5: /// comments + response types for Swagger.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Products;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

/// <summary>Product lookup for AI order matching.</summary>
[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class ProductLookupController : ControllerBase
{
    private readonly IProductLookup _lookup;

    public ProductLookupController(IProductLookup lookup)
    {
        _lookup = lookup;
    }

    /// <summary>Find one product by its exact name, SKU or alias.</summary>
    /// <remarks>
    /// Case and extra spaces are ignored; part of a word is NOT a match (use the list search for that).
    ///
    /// Sample requests:
    ///
    ///     GET /api/products/lookup?name=sugar
    ///     GET /api/products/lookup?name=CH-50
    ///
    /// </remarks>
    /// <param name="name">Name, SKU or alias, e.g. "sugar".</param>
    /// <response code="200">The matching product.</response>
    /// <response code="404">No product has this name, SKU or alias.</response>
    [HttpGet("lookup")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> Lookup([FromQuery] string? name)
    {
        ProductDto? product = await _lookup.FindExactAsync(name ?? "");
        if (product == null)
            throw new NotFoundException($"No product is called \"{name}\".");
        return Ok(product);
    }

    /// <summary>All active products with their aliases, for fuzzy matching.</summary>
    /// <response code="200">Every active product of your business.</response>
    [HttpGet("for-matching")]
    [ProducesResponseType(typeof(ProductDto[]), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductDto[]>> ForMatching()
    {
        return Ok(await _lookup.GetAllForMatchingAsync());
    }
}

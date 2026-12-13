// File: backend/OrderMind.Api/Controllers/ProductsController.cs
// Owner: Mehreen
// The controller only receives HTTP requests and passes them to IProductService.
// All the real work (search, sort, validation) lives in ProductService.
// UPDATED in Sprint 5: /// comments + response types, so Swagger shows descriptions,
// sample requests and every possible status code.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Products;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

/// <summary>Products: the catalogue of one wholesaler.</summary>
[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
    }

    /// <summary>List products, with search, sort and paging.</summary>
    /// <remarks>
    /// Search matches name, SKU or alias, ignoring case and extra spaces.
    /// An exact match (found with the hash table) comes first, then products that contain the text.
    ///
    /// Sample requests:
    ///
    ///     GET /api/products?search=sugar
    ///     GET /api/products?sort=price_desc&amp;page=1&amp;pageSize=20
    ///
    /// </remarks>
    /// <param name="search">Text to find, e.g. "cheeni", "CH-50" or "chee".</param>
    /// <param name="sort">name, name_desc, price, price_desc, stock or stock_desc. Empty = name, or best match first when searching.</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Items per page, 1 to 100.</param>
    /// <response code="200">One page of products, with the total count.</response>
    /// <response code="400">Unknown sort value.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ProductDto>>> List(
        [FromQuery] string? search,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _products.ListAsync(search, sort, page, pageSize));
    }

    /// <summary>Get one product.</summary>
    /// <response code="200">The product.</response>
    /// <response code="404">No active product with this id in your business.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> Get(int id)
    {
        return Ok(await _products.GetAsync(id));
    }

    /// <summary>Add a product.</summary>
    /// <remarks>
    /// stockQty is the opening stock; it is recorded as an "Opening stock" movement.
    /// After this, stock changes only through POST /api/products/{id}/stock.
    ///
    /// Sample request:
    ///
    ///     POST /api/products
    ///     {
    ///       "name": "Cheeni 50kg",
    ///       "sku": "CH-50",
    ///       "aliases": ["cheeni", "sugar", "shakar"],
    ///       "unit": "bag",
    ///       "price": 7500,
    ///       "stockQty": 40,
    ///       "minStock": 10
    ///     }
    ///
    /// </remarks>
    /// <response code="201">The new product.</response>
    /// <response code="400">Invalid input, e.g. empty name, price 0, or a SKU already used.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request)
    {
        ProductDto created = await _products.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>Edit a product's details (not its stock).</summary>
    /// <remarks>
    /// Send every field; missing ones count as empty. Stock cannot be changed here.
    ///
    /// Sample request:
    ///
    ///     PUT /api/products/2
    ///     {
    ///       "name": "Atta 20kg",
    ///       "sku": "AT-20",
    ///       "aliases": ["atta", "flour"],
    ///       "unit": "bag",
    ///       "price": 2500,
    ///       "minStock": 10
    ///     }
    ///
    /// </remarks>
    /// <response code="200">The updated product.</response>
    /// <response code="400">Invalid input.</response>
    /// <response code="404">No active product with this id in your business.</response>
    /// <response code="409">Someone else changed this product at the same moment.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] UpdateProductRequest request)
    {
        return Ok(await _products.UpdateAsync(id, request));
    }

    /// <summary>Delete a product (soft delete).</summary>
    /// <remarks>The product is hidden from lists, but old orders and its stock history still show it.</remarks>
    /// <response code="204">Deleted.</response>
    /// <response code="404">No active product with this id in your business.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _products.DeleteAsync(id);
        return NoContent();
    }
}

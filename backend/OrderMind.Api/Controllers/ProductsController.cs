// File: backend/OrderMind.Api/Controllers/ProductsController.cs
// Owner: Mehreen
// The controller only receives HTTP requests and passes them to IProductService.
// All the real work (search, sort, validation) lives in ProductService.

using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Products;
using OrderMind.Core.Services;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
    }

    // GET /api/products?search=cheeni&sort=price&page=1&pageSize=20
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> List(
        [FromQuery] string? search,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _products.ListAsync(search, sort, page, pageSize));
    }

    // GET /api/products/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> Get(int id)
    {
        return Ok(await _products.GetAsync(id));
    }

    // POST /api/products   -> 201 Created + the new product
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request)
    {
        ProductDto created = await _products.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    // PUT /api/products/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] UpdateProductRequest request)
    {
        return Ok(await _products.UpdateAsync(id, request));
    }

    // DELETE /api/products/5   -> 204 No Content
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _products.DeleteAsync(id);
        return NoContent();
    }
}

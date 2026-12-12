// File: backend/OrderMind.Core/Services/IProductService.cs
// Owner: Mehreen
// The list of things the product module can do. The controller only knows this interface.

using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Products;

namespace OrderMind.Core.Services;

public interface IProductService
{
    // search: matches name, SKU or alias (exact match first, then "contains")
    // sort:   name | name_desc | price | price_desc | stock | stock_desc
    Task<PagedResult<ProductDto>> ListAsync(string? search, string? sort, int page, int pageSize);

    Task<ProductDto> GetAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request);
    Task DeleteAsync(int id);
}

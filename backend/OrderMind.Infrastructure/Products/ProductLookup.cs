// File: backend/OrderMind.Infrastructure/Products/ProductLookup.cs
// Owner: Mehreen
// Momina's product lookup. Registered as "scoped" (one per HTTP request), so the
// product list and HashTable are built ONCE per request and reused for every order line.

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Products;
using OrderMind.Core.Entities;
using OrderMind.Core.Services;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Products;

public class ProductLookup : IProductLookup
{
    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    // Filled on first use, then reused (cache for this request only).
    private Product[]? _products;
    private ProductSearchIndex? _index;

    public ProductLookup(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task<ProductDto?> FindExactAsync(string nameOrAlias)
    {
        ProductSearchIndex index = await GetIndexAsync();
        Product? product = index.FindExact(nameOrAlias);
        return product == null ? null : ProductMapping.ToDto(product);
    }

    public async Task<ProductDto[]> GetAllForMatchingAsync()
    {
        Product[] products = await GetProductsAsync();

        ProductDto[] result = new ProductDto[products.Length];
        for (int i = 0; i < products.Length; i++)
            result[i] = ProductMapping.ToDto(products[i]);
        return result;
    }

    private async Task<Product[]> GetProductsAsync()
    {
        _products ??= await _db.Products
            .AsNoTracking()
            .Where(p => p.BusinessId == _user.BusinessId && p.IsActive)
            .OrderBy(p => p.Id)     // oldest first, so the first product keeps a shared alias
            .ToArrayAsync();
        return _products;
    }

    private async Task<ProductSearchIndex> GetIndexAsync()
    {
        _index ??= new ProductSearchIndex(await GetProductsAsync());
        return _index;
    }
}

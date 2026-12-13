// File: backend/OrderMind.Infrastructure/Products/ProductMapping.cs
// Owner: Mehreen
// Product entity -> ProductDto, in one place (used by ProductService and ProductLookup).

using OrderMind.Core.DTOs.Products;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Products;

public static class ProductMapping
{
    public static ProductDto ToDto(Product p) => new(
        p.Id,
        p.Name,
        p.Sku,
        p.GetAliasList().ToArray(),
        p.Unit,
        p.Price,
        p.StockQty,
        p.MinStock,
        p.StockQty <= p.MinStock,
        Utc(p.CreatedAt),
        Utc(p.UpdatedAt));

    // SQL Server gives dates back without "this is UTC", so we mark them as UTC.
    // Then JSON shows them ending in "Z" (project rule: ISO 8601 UTC).
    private static DateTime Utc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
}

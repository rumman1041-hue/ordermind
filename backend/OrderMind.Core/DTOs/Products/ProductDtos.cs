// File: backend/OrderMind.Core/DTOs/Products/ProductDtos.cs
// Owner: Mehreen
// DTO = Data Transfer Object: the exact shape of JSON going in and out of the API.
// We never send the Product entity itself, so the database design can change
// without breaking the phone app.

namespace OrderMind.Core.DTOs.Products;

// What the API sends back for one product.
public record ProductDto(
    int Id,
    string Name,
    string? Sku,
    string[] Aliases,
    string Unit,
    decimal Price,
    int StockQty,
    int MinStock,
    bool IsLowStock,          // true when StockQty <= MinStock (handy for a red badge on the phone)
    DateTime CreatedAt,
    DateTime UpdatedAt);

// What the phone sends to CREATE a product.
// StockQty here is the OPENING stock; after this, stock changes only through the stock endpoint.
// Fields are nullable on purpose so ProductService can give clear messages for missing values.
public record CreateProductRequest(
    string? Name,
    string? Sku,
    string[]? Aliases,
    string? Unit,
    decimal Price,
    int StockQty,
    int MinStock);

// What the phone sends to EDIT a product. No StockQty: stock is never edited directly.
public record UpdateProductRequest(
    string? Name,
    string? Sku,
    string[]? Aliases,
    string? Unit,
    decimal Price,
    int MinStock);

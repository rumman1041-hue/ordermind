// File: backend/OrderMind.Core/Entities/Product.cs
// Owner: Mehreen
// One row = one product that a business sells (for example "Cheeni 50kg bag").

namespace OrderMind.Core.Entities;

public class Product
{
    public int Id { get; set; }

    // Every table has BusinessId so one business never sees another business's data.
    // CHECK: use the same type Rumman uses for BusinessId (int or Guid).
    public int BusinessId { get; set; }

    public string Name { get; set; } = string.Empty;

    // Stock Keeping Unit, the shop's own product code. Optional, but unique inside a business.
    public string? Sku { get; set; }

    // Other names customers use for this product, comma separated.
    // Example: "cheeni, sugar, shakar". Momina's AI matching and your HashTable use these.
    public string? Aliases { get; set; }

    // How the product is counted: "bag", "carton", "kg", "piece".
    public string Unit { get; set; } = "piece";

    // Money is decimal(18,2) (set in ProductConfiguration).
    public decimal Price { get; set; }

    // Current quantity in stock. Never set this directly:
    // change it only through IInventoryService or the stock endpoint (Sprint 3).
    public int StockQty { get; set; }

    // When StockQty falls to or below this number, the product is "low stock" (Sprint 4).
    public int MinStock { get; set; }

    // Delete = set IsActive to false, so old orders still point to a real product.
    public bool IsActive { get; set; } = true;

    // Dates are stored in UTC.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Changes automatically on every update. If two people change stock at the same
    // moment, EF Core notices and throws instead of silently losing one change.
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public List<StockMovement> StockMovements { get; set; } = new();

    // Helper: turns "Cheeni, Sugar " into ["cheeni", "sugar"] (lower-case, trimmed),
    // ready to be used as HashTable keys.
    public IEnumerable<string> GetAliasList()
    {
        if (string.IsNullOrWhiteSpace(Aliases))
            return Enumerable.Empty<string>();

        return Aliases
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(a => a.ToLowerInvariant());
    }
}

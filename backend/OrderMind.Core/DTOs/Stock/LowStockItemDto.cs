// File: backend/OrderMind.Core/DTOs/Stock/LowStockItemDto.cs
// Owner: Mehreen

namespace OrderMind.Core.DTOs.Stock;

// One row of the low-stock list.
public record LowStockItemDto(
    int ProductId,
    string Name,
    string? Sku,
    string Unit,
    int StockQty,
    int MinStock,
    int Shortfall);   // MinStock - StockQty: how many to buy just to reach the minimum

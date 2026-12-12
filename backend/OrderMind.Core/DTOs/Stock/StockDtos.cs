// File: backend/OrderMind.Core/DTOs/Stock/StockDtos.cs
// Owner: Mehreen

namespace OrderMind.Core.DTOs.Stock;

// POST /api/products/{id}/stock
//   type = "in"     : goods arrived       -> stock goes UP by quantity
//   type = "out"    : damaged / own use   -> stock goes DOWN by quantity
//   type = "adjust" : after counting      -> stock becomes EXACTLY quantity
public record StockChangeRequest(string? Type, int Quantity, string? Note);

// One row of stock history.
public record StockMovementDto(
    int Id,
    string Type,          // StockIn, StockOut, OrderDeduct, OrderReturn, Adjustment
    int Quantity,
    int BalanceAfter,
    string? Note,
    int? OrderId,
    DateTime CreatedAt);

// What the API sends back after a stock change.
public record StockChangeResultDto(
    int ProductId,
    int StockQty,
    bool IsLowStock,
    StockMovementDto Movement);

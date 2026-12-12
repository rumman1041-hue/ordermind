// File: backend/OrderMind.Core/Entities/StockMovement.cs
// Owner: Mehreen
// One row = one change to a product's stock. This is the history ("ledger") of stock.
// StockQty on Product is the current total; StockMovements explain how it got there.

namespace OrderMind.Core.Entities;

public enum StockMovementType
{
    StockIn,      // goods arrived from a supplier (Stock in screen)
    StockOut,     // goods removed by hand: damaged, expired, own use (Stock out screen)
    OrderDeduct,  // an order was confirmed (IInventoryService.Deduct, called by Abeera)
    OrderReturn,  // an order was cancelled (IInventoryService.Return, called by Abeera)
    Adjustment    // correction after counting the stock
}

public class StockMovement
{
    public int Id { get; set; }

    // CHECK: same type as Rumman's BusinessId.
    public int BusinessId { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public StockMovementType Type { get; set; }

    // Always a positive number. Type says whether stock went up or down.
    public int Quantity { get; set; }

    // StockQty of the product right after this movement. Makes the history easy to read
    // and easy to check in tests.
    public int BalanceAfter { get; set; }

    // Filled only for OrderDeduct / OrderReturn. No foreign key yet because the
    // Orders table belongs to Abeera; it can be added later if the team agrees.
    public int? OrderId { get; set; }

    // Free text: supplier name, reason for stock out, and so on.
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// File: backend/OrderMind.Core/Common/InsufficientStockException.cs
// Owner: Mehreen
// Thrown when there is not enough stock. The API turns it into 409 Conflict.
// Used by stock out now, and by IInventoryService.Deduct (orders) in Part 4.

namespace OrderMind.Core.Common;

// One product that is short: what was asked for and what is really there.
public record StockShortage(int ProductId, string ProductName, int Requested, int Available);

public class InsufficientStockException : Exception
{
    public IReadOnlyList<StockShortage> Shortages { get; }

    public InsufficientStockException(IReadOnlyList<StockShortage> shortages)
        : base("Not enough stock.")
    {
        Shortages = shortages;
    }
}

// File: backend/OrderMind.Core/Services/IInventoryService.cs
// Owner: Mehreen (used by Abeera's Orders module)
//
// HOW ABEERA USES IT
//   Confirm order:  await _inventory.DeductAsync(order.Id, items);
//   Cancel order:   await _inventory.ReturnAsync(order.Id, items);
//
//   If Abeera starts her own transaction first (to save the order status in the same
//   transaction), these methods JOIN it instead of starting a new one. So "order confirmed"
//   and "stock deducted" are saved together, or not at all.

namespace OrderMind.Core.Services;

// One order line: which product and how many.
public record OrderStockItem(int ProductId, int Quantity);

public interface IInventoryService
{
    // Takes stock for every item of the order.
    // If ANY item is short: throws InsufficientStockException (API: 409) listing every short
    // item, and NOTHING changes. Throws ConflictException if this order was already deducted.
    Task DeductAsync(int orderId, IReadOnlyList<OrderStockItem> items);

    // Puts stock back when an order is cancelled.
    // Throws ConflictException if more is returned than was deducted for this order
    // (so cancelling twice can never add stock twice).
    Task ReturnAsync(int orderId, IReadOnlyList<OrderStockItem> items);
}

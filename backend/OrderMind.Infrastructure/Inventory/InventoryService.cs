// File: backend/OrderMind.Infrastructure/Inventory/InventoryService.cs
// Owner: Mehreen
// Deduct (order confirmed) and Return (order cancelled) for MANY products at once.
//
// The two-phase rule that keeps stock correct:
//   PHASE 1 - CHECK every item first (nothing is changed yet).
//   PHASE 2 - CHANGE every item, only if all checks passed.
// Both phases run inside one transaction, so a crash half-way also saves nothing.

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.Entities;
using OrderMind.Core.Services;
using OrderMind.Dsa;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Inventory;

public class InventoryService : IInventoryService
{
    private static readonly IComparer<OrderStockItem> ByProductId =
        Comparer<OrderStockItem>.Create((a, b) => a.ProductId.CompareTo(b.ProductId));

    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public InventoryService(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    // ============================ DEDUCT ============================
    public async Task DeductAsync(int orderId, IReadOnlyList<OrderStockItem> items)
    {
        OrderStockItem[] lines = PrepareLines(orderId, items);

        await RunInTransactionAsync(async () =>
        {
            // Never deduct the same order twice (e.g. "Confirm" tapped twice).
            Dictionary<int, int> outstanding = await OutstandingByProductAsync(orderId);
            foreach (int qty in outstanding.Values)
            {
                if (qty > 0)
                    throw new ConflictException($"Stock for order {orderId} was already deducted.");
            }

            Dictionary<int, Product> products = await LoadProductsAsync(lines, activeOnly: true);

            // ---------- PHASE 1: check ALL items, collect EVERY shortage ----------
            var shortages = new List<StockShortage>();
            foreach (OrderStockItem line in lines)
            {
                Product p = products[line.ProductId];
                if (line.Quantity > p.StockQty)
                    shortages.Add(new StockShortage(p.Id, p.Name, line.Quantity, p.StockQty));
            }

            if (shortages.Count > 0)
                throw new InsufficientStockException(shortages);   // nothing has been changed

            // ---------- PHASE 2: change ALL items ----------
            DateTime now = DateTime.UtcNow;
            foreach (OrderStockItem line in lines)
            {
                Product p = products[line.ProductId];
                p.StockQty -= line.Quantity;
                p.UpdatedAt = now;
                _db.StockMovements.Add(NewMovement(p, StockMovementType.OrderDeduct, line.Quantity, orderId, now));
            }

            await _db.SaveChangesAsync();
        });
    }

    // ============================ RETURN ============================
    public async Task ReturnAsync(int orderId, IReadOnlyList<OrderStockItem> items)
    {
        OrderStockItem[] lines = PrepareLines(orderId, items);

        await RunInTransactionAsync(async () =>
        {
            // How much of each product is still "out" for this order (deducted - returned)?
            Dictionary<int, int> outstanding = await OutstandingByProductAsync(orderId);

            // ---------- PHASE 1: check ----------
            var problems = new List<string>();
            foreach (OrderStockItem line in lines)
            {
                int stillOut = outstanding.GetValueOrDefault(line.ProductId);
                if (line.Quantity > stillOut)
                    problems.Add($"product {line.ProductId}: can return at most {stillOut}");
            }

            if (problems.Count > 0)
            {
                throw new ConflictException(
                    $"Cannot return stock for order {orderId}: " + string.Join("; ", problems) + ".");
            }

            // A product deleted after the order was placed still gets its stock back.
            Dictionary<int, Product> products = await LoadProductsAsync(lines, activeOnly: false);

            // ---------- PHASE 2: change ----------
            DateTime now = DateTime.UtcNow;
            foreach (OrderStockItem line in lines)
            {
                Product p = products[line.ProductId];
                p.StockQty += line.Quantity;
                p.UpdatedAt = now;
                _db.StockMovements.Add(NewMovement(p, StockMovementType.OrderReturn, line.Quantity, orderId, now));
            }

            await _db.SaveChangesAsync();
        });
    }

    // ============================ HELPERS ============================

    // If the caller (Abeera's order code) already started a transaction, join it:
    // the caller decides when to commit. Otherwise start and commit our own.
    private async Task RunInTransactionAsync(Func<Task> work)
    {
        if (_db.Database.CurrentTransaction != null)
        {
            await work();
            return;
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        await work();                        // if this throws, the transaction rolls back
        await transaction.CommitAsync();
    }

    // Checks the input, then COMBINES lines for the same product:
    //   [Atta x3, Ghee x1, Atta x4]  ->  [Atta x7, Ghee x1]
    // Otherwise "3 then 4" could each pass the check against a stock of 6, but 7 > 6.
    // Combining uses merge sort: sort by product id, then add up neighbours.
    private static OrderStockItem[] PrepareLines(int orderId, IReadOnlyList<OrderStockItem>? items)
    {
        var errors = new Dictionary<string, string[]>();

        if (orderId <= 0)
            errors["orderId"] = new[] { "Order id must be greater than 0." };

        if (items == null || items.Count == 0)
        {
            errors["items"] = new[] { "The order has no items." };
        }
        else
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] == null || items[i].ProductId <= 0)
                    errors[$"items[{i}].productId"] = new[] { "Product id must be greater than 0." };
                else if (items[i].Quantity <= 0)
                    errors[$"items[{i}].quantity"] = new[] { "Quantity must be greater than 0." };
            }
        }

        if (errors.Count > 0)
            throw new ValidationFailedException("Invalid order items.", errors);

        OrderStockItem[] sorted = Sorting.MergeSort(items!, ByProductId);

        var combined = new List<OrderStockItem>();
        foreach (OrderStockItem item in sorted)
        {
            if (combined.Count > 0 && combined[^1].ProductId == item.ProductId)
                combined[^1] = combined[^1] with { Quantity = combined[^1].Quantity + item.Quantity };
            else
                combined.Add(item);
        }

        return combined.ToArray();
    }

    // Loads every product of the order in ONE query. Missing products -> 404.
    private async Task<Dictionary<int, Product>> LoadProductsAsync(OrderStockItem[] lines, bool activeOnly)
    {
        // A List (not an array): in .NET 10, array.Contains inside a database query can pick
        // a method EF Core cannot turn into SQL. List.Contains always becomes "WHERE Id IN (...)".
        var ids = new List<int>(lines.Length);
        foreach (OrderStockItem line in lines)
            ids.Add(line.ProductId);

        Dictionary<int, Product> products = await _db.Products
            .Where(p => ids.Contains(p.Id) && p.BusinessId == _user.BusinessId && (!activeOnly || p.IsActive))
            .ToDictionaryAsync(p => p.Id);

        var missing = new List<int>();
        foreach (int id in ids)
        {
            if (!products.ContainsKey(id))
                missing.Add(id);
        }

        if (missing.Count > 0)
            throw new NotFoundException($"Product(s) not found: {string.Join(", ", missing)}.");

        return products;
    }

    // From the stock history: for each product, deducted minus returned for this order.
    private async Task<Dictionary<int, int>> OutstandingByProductAsync(int orderId)
    {
        var rows = await _db.StockMovements
            .Where(m => m.BusinessId == _user.BusinessId
                        && m.OrderId == orderId
                        && (m.Type == StockMovementType.OrderDeduct || m.Type == StockMovementType.OrderReturn))
            .Select(m => new { m.ProductId, m.Type, m.Quantity })
            .ToListAsync();

        var result = new Dictionary<int, int>();
        foreach (var row in rows)
        {
            int signed = row.Type == StockMovementType.OrderDeduct ? row.Quantity : -row.Quantity;
            result[row.ProductId] = result.GetValueOrDefault(row.ProductId) + signed;
        }
        return result;
    }

    private StockMovement NewMovement(Product p, StockMovementType type, int quantity, int orderId, DateTime now)
    {
        return new StockMovement
        {
            BusinessId = _user.BusinessId,
            ProductId = p.Id,
            Type = type,
            Quantity = quantity,
            BalanceAfter = p.StockQty,   // StockQty was already changed above
            OrderId = orderId,
            Note = type == StockMovementType.OrderDeduct ? $"Order #{orderId} confirmed" : $"Order #{orderId} cancelled",
            CreatedAt = now
        };
    }
}

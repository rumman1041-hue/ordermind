// File: backend/OrderMind.Infrastructure/Inventory/StockService.cs
// Owner: Mehreen
// Stock in / stock out / adjust. The product's StockQty and the StockMovement row are
// saved in ONE database transaction: either both are saved, or neither is.

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Stock;
using OrderMind.Core.Entities;
using OrderMind.Core.Services;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Infrastructure.Inventory;

public class StockService : IStockService
{
    private const int MaxNoteLength = 200;

    private readonly AppDbContext _db;
    private readonly ICurrentUser _user;

    public StockService(AppDbContext db, ICurrentUser user)
    {
        _db = db;
        _user = user;
    }

    public async Task<StockChangeResultDto> ChangeStockAsync(int productId, StockChangeRequest request)
    {
        // ---------- 1. Check the input before touching the database ----------
        string type = (request.Type ?? "").Trim().ToLowerInvariant();
        string? note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        var errors = new Dictionary<string, string[]>();

        if (type != "in" && type != "out" && type != "adjust")
            errors["type"] = new[] { "Type must be in, out or adjust." };
        else if (type != "adjust" && request.Quantity <= 0)
            errors["quantity"] = new[] { "Quantity must be greater than 0." };
        else if (type == "adjust" && request.Quantity < 0)
            errors["quantity"] = new[] { "Counted quantity cannot be negative." };

        if (note != null && note.Length > MaxNoteLength)
            errors["note"] = new[] { $"Note must be {MaxNoteLength} characters or fewer." };

        if (errors.Count > 0)
            throw new ValidationFailedException("Invalid stock change.", errors);

        // ---------- 2. Start the transaction ----------
        // "await using" means: if anything below throws before CommitAsync,
        // the transaction is rolled back automatically and NOTHING is saved.
        await using var transaction = await _db.Database.BeginTransactionAsync();

        Product product = await _db.Products.FirstOrDefaultAsync(
                p => p.Id == productId && p.BusinessId == _user.BusinessId && p.IsActive)
            ?? throw new NotFoundException($"Product {productId} was not found.");

        int before = product.StockQty;
        int quantity = request.Quantity;
        int after;
        int moved;
        StockMovementType movementType;

        // ---------- 3. Work out the new stock ----------
        switch (type)
        {
            case "in":
                after = before + quantity;
                moved = quantity;
                movementType = StockMovementType.StockIn;
                break;

            case "out":
                if (quantity > before)
                {
                    throw new InsufficientStockException(new[]
                    {
                        new StockShortage(product.Id, product.Name, quantity, before)
                    });
                }
                after = before - quantity;
                moved = quantity;
                movementType = StockMovementType.StockOut;
                break;

            default: // "adjust"
                if (quantity == before)
                {
                    throw new ValidationFailedException("Invalid stock change.", new Dictionary<string, string[]>
                    {
                        ["quantity"] = new[] { "Counted quantity is the same as current stock. Nothing to change." }
                    });
                }
                after = quantity;
                moved = Math.Abs(quantity - before);
                movementType = StockMovementType.Adjustment;
                note = $"Counted {quantity} (was {before})" + (note == null ? "" : $": {note}");
                break;
        }

        // ---------- 4. Change stock AND write history, then commit ----------
        DateTime now = DateTime.UtcNow;
        product.StockQty = after;
        product.UpdatedAt = now;

        var movement = new StockMovement
        {
            BusinessId = _user.BusinessId,
            ProductId = product.Id,
            Type = movementType,
            Quantity = moved,
            BalanceAfter = after,
            Note = note,
            CreatedAt = now
        };
        _db.StockMovements.Add(movement);

        // If someone else changed this product a moment ago, RowVersion makes this throw
        // DbUpdateConcurrencyException (the API returns 409 "changed by someone else").
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new StockChangeResultDto(
            product.Id,
            product.StockQty,
            product.StockQty <= product.MinStock,
            ToDto(movement));
    }

    public static StockMovementDto ToDto(StockMovement m) => new(
        m.Id,
        m.Type.ToString(),
        m.Quantity,
        m.BalanceAfter,
        m.Note,
        m.OrderId,
        DateTime.SpecifyKind(m.CreatedAt, DateTimeKind.Utc));
}

// File: backend/OrderMind.Tests/InventoryServiceTests.cs
// Owner: Mehreen
// Real SQL Server test database (see Helpers/SqlTestDatabase.cs).
// The most important test is Deduct_OneItemShort_ChangesNothing.

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.Entities;
using OrderMind.Core.Services;
using OrderMind.Infrastructure.Data;
using OrderMind.Infrastructure.Inventory;
using OrderMind.Tests.Helpers;
using Xunit;

namespace OrderMind.Tests;

public sealed class InventoryTestDatabase : SqlTestDatabase
{
    public InventoryTestDatabase() : base("OrderMindTest_Inventory") { }
}

public class InventoryServiceTests : IClassFixture<InventoryTestDatabase>
{
    private readonly InventoryTestDatabase _database;

    public InventoryServiceTests(InventoryTestDatabase database)
    {
        _database = database;
    }

    // ---------- helpers ----------

    private async Task<int> SeedProductAsync(int businessId, string name, int stock)
    {
        await using AppDbContext db = _database.CreateContext();
        var product = new Product
        {
            BusinessId = businessId,
            Name = name,
            Unit = "bag",
            Price = 1000m,
            StockQty = stock,
            MinStock = 0
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product.Id;
    }

    private async Task<int> StockOfAsync(int productId)
    {
        await using AppDbContext db = _database.CreateContext();
        return await db.Products.Where(p => p.Id == productId).Select(p => p.StockQty).SingleAsync();
    }

    private async Task<int> MovementCountAsync(int productId, StockMovementType type)
    {
        await using AppDbContext db = _database.CreateContext();
        return await db.StockMovements.CountAsync(m => m.ProductId == productId && m.Type == type);
    }

    // Runs one service call with its own fresh DbContext (like one HTTP request).
    private async Task RunAsync(int businessId, Func<InventoryService, Task> action)
    {
        await using AppDbContext db = _database.CreateContext();
        await action(new InventoryService(db, new TestCurrentUser(businessId)));
    }

    // ---------- DEDUCT ----------

    [Fact]
    public async Task Deduct_AllInStock_TakesStockFromEveryItem()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 10);
        int ghee = await SeedProductAsync(business, "Ghee", 5);

        await RunAsync(business, s => s.DeductAsync(101, new[]
        {
            new OrderStockItem(atta, 4),
            new OrderStockItem(ghee, 5)
        }));

        Assert.Equal(6, await StockOfAsync(atta));
        Assert.Equal(0, await StockOfAsync(ghee));
        Assert.Equal(1, await MovementCountAsync(atta, StockMovementType.OrderDeduct));
        Assert.Equal(1, await MovementCountAsync(ghee, StockMovementType.OrderDeduct));
    }

    [Fact]
    public async Task Deduct_OneItemShort_ChangesNothing()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 10);   // enough
        int ghee = await SeedProductAsync(business, "Ghee", 2);    // NOT enough for 5

        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() =>
            RunAsync(business, s => s.DeductAsync(102, new[]
            {
                new OrderStockItem(atta, 4),
                new OrderStockItem(ghee, 5)
            })));

        // Only Ghee is reported...
        StockShortage shortage = Assert.Single(ex.Shortages);
        Assert.Equal(ghee, shortage.ProductId);
        Assert.Equal(5, shortage.Requested);
        Assert.Equal(2, shortage.Available);

        // ...and Atta was NOT touched either: all or nothing.
        Assert.Equal(10, await StockOfAsync(atta));
        Assert.Equal(2, await StockOfAsync(ghee));
        Assert.Equal(0, await MovementCountAsync(atta, StockMovementType.OrderDeduct));
    }

    [Fact]
    public async Task Deduct_ReportsEveryShortItem()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 1);
        int ghee = await SeedProductAsync(business, "Ghee", 1);

        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() =>
            RunAsync(business, s => s.DeductAsync(103, new[]
            {
                new OrderStockItem(atta, 2),
                new OrderStockItem(ghee, 3)
            })));

        Assert.Equal(2, ex.Shortages.Count);
    }

    [Fact]
    public async Task Deduct_SameProductTwice_IsCombinedBeforeChecking()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 6);

        // 3 and 4 each fit in 6, but together 7 does not.
        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() =>
            RunAsync(business, s => s.DeductAsync(104, new[]
            {
                new OrderStockItem(atta, 3),
                new OrderStockItem(atta, 4)
            })));

        Assert.Equal(7, ex.Shortages[0].Requested);
        Assert.Equal(6, await StockOfAsync(atta));
    }

    [Fact]
    public async Task Deduct_SameOrderTwice_IsRejected()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 10);
        var items = new[] { new OrderStockItem(atta, 2) };

        await RunAsync(business, s => s.DeductAsync(105, items));
        await Assert.ThrowsAsync<ConflictException>(() => RunAsync(business, s => s.DeductAsync(105, items)));

        Assert.Equal(8, await StockOfAsync(atta));   // taken once, not twice
    }

    [Theory]
    [InlineData(0, 1, 1)]     // bad order id
    [InlineData(106, 0, 1)]   // bad product id
    [InlineData(106, 1, 0)]   // zero quantity
    [InlineData(106, 1, -3)]  // negative quantity
    public async Task Deduct_BadInput_IsRejected(int orderId, int productId, int quantity)
    {
        int business = SqlTestDatabase.NewBusinessId();

        await Assert.ThrowsAsync<ValidationFailedException>(() =>
            RunAsync(business, s => s.DeductAsync(orderId, new[] { new OrderStockItem(productId, quantity) })));
    }

    [Fact]
    public async Task Deduct_NoItems_IsRejected()
    {
        int business = SqlTestDatabase.NewBusinessId();

        await Assert.ThrowsAsync<ValidationFailedException>(() =>
            RunAsync(business, s => s.DeductAsync(107, Array.Empty<OrderStockItem>())));
    }

    [Fact]
    public async Task Deduct_ProductOfAnotherBusiness_IsNotFound_AndNothingChanges()
    {
        int owner = SqlTestDatabase.NewBusinessId();
        int stranger = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(owner, "Atta", 10);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            RunAsync(stranger, s => s.DeductAsync(108, new[] { new OrderStockItem(atta, 1) })));

        Assert.Equal(10, await StockOfAsync(atta));
    }

    [Fact]
    public async Task Deduct_InsideCallersTransaction_IsUndoneWhenCallerRollsBack()
    {
        // This is how Abeera's "confirm order" will work: she starts a transaction,
        // saves the order and deducts stock. If her part fails and she rolls back,
        // the stock change must disappear too.
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 10);

        await using (AppDbContext db = _database.CreateContext())
        {
            await using var transaction = await db.Database.BeginTransactionAsync();
            var service = new InventoryService(db, new TestCurrentUser(business));

            await service.DeductAsync(109, new[] { new OrderStockItem(atta, 4) });
            await transaction.RollbackAsync();   // the caller changes its mind
        }

        Assert.Equal(10, await StockOfAsync(atta));
        Assert.Equal(0, await MovementCountAsync(atta, StockMovementType.OrderDeduct));
    }

    // ---------- RETURN ----------

    [Fact]
    public async Task Return_AfterDeduct_PutsStockBack()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 10);
        var items = new[] { new OrderStockItem(atta, 4) };

        await RunAsync(business, s => s.DeductAsync(110, items));
        await RunAsync(business, s => s.ReturnAsync(110, items));

        Assert.Equal(10, await StockOfAsync(atta));
        Assert.Equal(1, await MovementCountAsync(atta, StockMovementType.OrderReturn));
    }

    [Fact]
    public async Task Return_Twice_IsRejected_StockNotAddedTwice()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 10);
        var items = new[] { new OrderStockItem(atta, 4) };

        await RunAsync(business, s => s.DeductAsync(111, items));
        await RunAsync(business, s => s.ReturnAsync(111, items));
        await Assert.ThrowsAsync<ConflictException>(() => RunAsync(business, s => s.ReturnAsync(111, items)));

        Assert.Equal(10, await StockOfAsync(atta));   // not 14
    }

    [Fact]
    public async Task Return_WithoutDeduct_IsRejected()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 10);

        await Assert.ThrowsAsync<ConflictException>(() =>
            RunAsync(business, s => s.ReturnAsync(112, new[] { new OrderStockItem(atta, 1) })));

        Assert.Equal(10, await StockOfAsync(atta));
    }

    [Fact]
    public async Task DeductAgain_AfterFullReturn_IsAllowed()
    {
        // Confirm -> cancel -> confirm again (e.g. the customer changed their mind twice).
        int business = SqlTestDatabase.NewBusinessId();
        int atta = await SeedProductAsync(business, "Atta", 10);
        var items = new[] { new OrderStockItem(atta, 3) };

        await RunAsync(business, s => s.DeductAsync(113, items));
        await RunAsync(business, s => s.ReturnAsync(113, items));
        await RunAsync(business, s => s.DeductAsync(113, items));

        Assert.Equal(7, await StockOfAsync(atta));
    }
}

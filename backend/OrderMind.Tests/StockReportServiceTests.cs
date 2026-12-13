// File: backend/OrderMind.Tests/StockReportServiceTests.cs
// Owner: Mehreen
// Real SQL Server test database (see Helpers/SqlTestDatabase.cs).

using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Common;
using OrderMind.Core.DTOs.Stock;
using OrderMind.Core.Entities;
using OrderMind.Infrastructure.Data;
using OrderMind.Infrastructure.Inventory;
using OrderMind.Tests.Helpers;
using Xunit;

namespace OrderMind.Tests;

public sealed class ReportTestDatabase : SqlTestDatabase
{
    public ReportTestDatabase() : base("OrderMindTest_Reports") { }
}

public class StockReportServiceTests : IClassFixture<ReportTestDatabase>
{
    private readonly ReportTestDatabase _database;

    public StockReportServiceTests(ReportTestDatabase database)
    {
        _database = database;
    }

    private async Task<int> SeedProductAsync(int businessId, string name, int stock, int min, bool active = true)
    {
        await using AppDbContext db = _database.CreateContext();
        var product = new Product
        {
            BusinessId = businessId,
            Name = name,
            Unit = "bag",
            Price = 100m,
            StockQty = stock,
            MinStock = min,
            IsActive = active
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product.Id;
    }

    private async Task SeedMovementAsync(int businessId, int productId, int balanceAfter, DateTime when)
    {
        await using AppDbContext db = _database.CreateContext();
        db.StockMovements.Add(new StockMovement
        {
            BusinessId = businessId,
            ProductId = productId,
            Type = StockMovementType.StockIn,
            Quantity = 1,
            BalanceAfter = balanceAfter,
            CreatedAt = when
        });
        await db.SaveChangesAsync();
    }

    private async Task<T> RunAsync<T>(int businessId, Func<StockReportService, Task<T>> action)
    {
        await using AppDbContext db = _database.CreateContext();
        return await action(new StockReportService(db, new TestCurrentUser(businessId)));
    }

    private static string[] Names(PagedResult<LowStockItemDto> result)
    {
        string[] names = new string[result.Items.Length];
        for (int i = 0; i < names.Length; i++)
            names[i] = result.Items[i].Name;
        return names;
    }

    // ---------- low stock ----------

    [Fact]
    public async Task LowStock_OnlyAtOrBelowMinimum_MostShortFirst()
    {
        int business = SqlTestDatabase.NewBusinessId();
        await SeedProductAsync(business, "Ghee 5L", stock: 3, min: 4);      // short by 1
        await SeedProductAsync(business, "Atta 20kg", stock: 2, min: 10);   // short by 8
        await SeedProductAsync(business, "Daal 1kg", stock: 5, min: 5);     // exactly at minimum
        await SeedProductAsync(business, "Cheeni 50kg", stock: 0, min: 5);  // short by 5
        await SeedProductAsync(business, "Chawal 10kg", stock: 50, min: 5); // fine, not listed

        var result = await RunAsync(business, s => s.GetLowStockAsync(1, 20));

        Assert.Equal(new[] { "Atta 20kg", "Cheeni 50kg", "Ghee 5L", "Daal 1kg" }, Names(result));
        Assert.Equal(4, result.Total);
        Assert.Equal(8, result.Items[0].Shortfall);
    }

    [Fact]
    public async Task LowStock_SameShortfall_AlphabeticalByName()
    {
        int business = SqlTestDatabase.NewBusinessId();
        await SeedProductAsync(business, "Zeera", stock: 1, min: 3);
        await SeedProductAsync(business, "Besan", stock: 2, min: 4);

        var result = await RunAsync(business, s => s.GetLowStockAsync(1, 20));

        Assert.Equal(new[] { "Besan", "Zeera" }, Names(result));
    }

    [Fact]
    public async Task LowStock_Paging_TakesTheRightSlice()
    {
        int business = SqlTestDatabase.NewBusinessId();
        await SeedProductAsync(business, "A", stock: 0, min: 5);   // short 5
        await SeedProductAsync(business, "B", stock: 0, min: 4);   // short 4
        await SeedProductAsync(business, "C", stock: 0, min: 3);   // short 3
        await SeedProductAsync(business, "D", stock: 0, min: 2);   // short 2
        await SeedProductAsync(business, "E", stock: 0, min: 1);   // short 1

        var page2 = await RunAsync(business, s => s.GetLowStockAsync(2, 2));
        var page3 = await RunAsync(business, s => s.GetLowStockAsync(3, 2));
        var page9 = await RunAsync(business, s => s.GetLowStockAsync(9, 2));

        Assert.Equal(new[] { "C", "D" }, Names(page2));
        Assert.Equal(new[] { "E" }, Names(page3));
        Assert.Empty(page9.Items);
        Assert.Equal(5, page9.Total);
    }

    [Fact]
    public async Task LowStock_IgnoresDeletedProducts_AndOtherBusinesses()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int other = SqlTestDatabase.NewBusinessId();
        await SeedProductAsync(business, "Mine", stock: 0, min: 5);
        await SeedProductAsync(business, "Deleted", stock: 0, min: 5, active: false);
        await SeedProductAsync(other, "Theirs", stock: 0, min: 5);

        var result = await RunAsync(business, s => s.GetLowStockAsync(1, 20));

        Assert.Equal(new[] { "Mine" }, Names(result));
    }

    [Fact]
    public async Task LowStock_NothingLow_EmptyList()
    {
        int business = SqlTestDatabase.NewBusinessId();
        await SeedProductAsync(business, "Plenty", stock: 100, min: 5);

        var result = await RunAsync(business, s => s.GetLowStockAsync(1, 20));

        Assert.Empty(result.Items);
        Assert.Equal(0, result.Total);
    }

    // ---------- movements ----------

    [Fact]
    public async Task Movements_NewestFirst_AndPaged()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(business, "Atta", stock: 30, min: 5);
        var day = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
        await SeedMovementAsync(business, id, balanceAfter: 10, day);
        await SeedMovementAsync(business, id, balanceAfter: 20, day.AddDays(1));
        await SeedMovementAsync(business, id, balanceAfter: 30, day.AddDays(2));

        var page1 = await RunAsync(business, s => s.GetMovementsAsync(id, 1, 2));
        var page2 = await RunAsync(business, s => s.GetMovementsAsync(id, 2, 2));

        Assert.Equal(3, page1.Total);
        Assert.Equal(30, page1.Items[0].BalanceAfter);   // newest
        Assert.Equal(20, page1.Items[1].BalanceAfter);
        Assert.Equal(10, Assert.Single(page2.Items).BalanceAfter);
    }

    [Fact]
    public async Task Movements_OfDeletedProduct_StillReadable()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(business, "Old", stock: 0, min: 0, active: false);
        await SeedMovementAsync(business, id, balanceAfter: 5, DateTime.UtcNow);

        var result = await RunAsync(business, s => s.GetMovementsAsync(id, 1, 20));

        Assert.Single(result.Items);
    }

    [Fact]
    public async Task Movements_OtherBusinessProduct_IsNotFound()
    {
        int owner = SqlTestDatabase.NewBusinessId();
        int stranger = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(owner, "Atta", stock: 10, min: 5);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            RunAsync(stranger, s => s.GetMovementsAsync(id, 1, 20)));
    }
}

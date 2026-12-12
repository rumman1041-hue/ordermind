// File: backend/OrderMind.Tests/StockServiceTests.cs
// Owner: Mehreen
// These run against a real SQL Server test database (see Helpers/SqlTestDatabase.cs).

using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Common;
using OrderMind.Core.DTOs.Stock;
using OrderMind.Core.Entities;
using OrderMind.Infrastructure.Data;
using OrderMind.Infrastructure.Inventory;
using OrderMind.Tests.Helpers;
using Xunit;

namespace OrderMind.Tests;

// One test database for all tests in this class.
public sealed class StockTestDatabase : SqlTestDatabase
{
    public StockTestDatabase() : base("OrderMindTest_Stock") { }
}

public class StockServiceTests : IClassFixture<StockTestDatabase>
{
    private readonly StockTestDatabase _database;

    public StockServiceTests(StockTestDatabase database)
    {
        _database = database;
    }

    // Puts one product straight into the database and returns its id.
    private async Task<int> SeedProductAsync(int businessId, int stock, int minStock = 5)
    {
        await using AppDbContext db = _database.CreateContext();
        var product = new Product
        {
            BusinessId = businessId,
            Name = "Atta 20kg",
            Unit = "bag",
            Price = 2400m,
            StockQty = stock,
            MinStock = minStock
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product.Id;
    }

    private StockService CreateService(AppDbContext db, int businessId) =>
        new(db, new TestCurrentUser(businessId));

    private async Task<(int stock, int movements)> ReadStateAsync(int productId)
    {
        await using AppDbContext db = _database.CreateContext();
        int stock = await db.Products.Where(p => p.Id == productId).Select(p => p.StockQty).SingleAsync();
        int movements = await db.StockMovements.CountAsync(m => m.ProductId == productId);
        return (stock, movements);
    }

    [Fact]
    public async Task StockIn_IncreasesStock_AndWritesOneMovement()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(business, stock: 10);

        await using AppDbContext db = _database.CreateContext();
        StockChangeResultDto result = await CreateService(db, business)
            .ChangeStockAsync(id, new StockChangeRequest("in", 15, "From supplier"));

        Assert.Equal(25, result.StockQty);
        Assert.Equal("StockIn", result.Movement.Type);
        Assert.Equal(25, result.Movement.BalanceAfter);
        Assert.Equal((25, 1), await ReadStateAsync(id));
    }

    [Fact]
    public async Task StockOut_DecreasesStock()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(business, stock: 10, minStock: 5);

        await using AppDbContext db = _database.CreateContext();
        StockChangeResultDto result = await CreateService(db, business)
            .ChangeStockAsync(id, new StockChangeRequest("out", 6, "Damaged bags"));

        Assert.Equal(4, result.StockQty);
        Assert.True(result.IsLowStock);              // 4 <= 5
        Assert.Equal((4, 1), await ReadStateAsync(id));
    }

    [Fact]
    public async Task StockOut_MoreThanAvailable_Throws_AndChangesNothing()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(business, stock: 3);

        await using AppDbContext db = _database.CreateContext();
        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() =>
            CreateService(db, business).ChangeStockAsync(id, new StockChangeRequest("out", 5, null)));

        Assert.Equal(5, ex.Shortages[0].Requested);
        Assert.Equal(3, ex.Shortages[0].Available);
        Assert.Equal((3, 0), await ReadStateAsync(id));   // stock unchanged, no history row
    }

    [Fact]
    public async Task Adjust_SetsCountedQuantity_AndWritesAdjustment()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(business, stock: 10);

        await using AppDbContext db = _database.CreateContext();
        StockChangeResultDto result = await CreateService(db, business)
            .ChangeStockAsync(id, new StockChangeRequest("adjust", 7, "Monthly count"));

        Assert.Equal(7, result.StockQty);
        Assert.Equal("Adjustment", result.Movement.Type);
        Assert.Equal(3, result.Movement.Quantity);   // difference between 10 and 7
        Assert.Equal("Counted 7 (was 10): Monthly count", result.Movement.Note);
        Assert.Equal((7, 1), await ReadStateAsync(id));
    }

    [Fact]
    public async Task Adjust_ToSameQuantity_IsRejected()
    {
        int business = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(business, stock: 10);

        await using AppDbContext db = _database.CreateContext();
        await Assert.ThrowsAsync<ValidationFailedException>(() =>
            CreateService(db, business).ChangeStockAsync(id, new StockChangeRequest("adjust", 10, null)));

        Assert.Equal((10, 0), await ReadStateAsync(id));
    }

    [Theory]
    [InlineData("in", 0)]
    [InlineData("out", -2)]
    [InlineData("adjust", -1)]
    [InlineData("sell", 5)]
    [InlineData(null, 5)]
    public async Task BadInput_IsRejected_AndChangesNothing(string? type, int quantity)
    {
        int business = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(business, stock: 10);

        await using AppDbContext db = _database.CreateContext();
        await Assert.ThrowsAsync<ValidationFailedException>(() =>
            CreateService(db, business).ChangeStockAsync(id, new StockChangeRequest(type, quantity, null)));

        Assert.Equal((10, 0), await ReadStateAsync(id));
    }

    [Fact]
    public async Task OtherBusinessProduct_IsNotFound()
    {
        int owner = SqlTestDatabase.NewBusinessId();
        int stranger = SqlTestDatabase.NewBusinessId();
        int id = await SeedProductAsync(owner, stock: 10);

        await using AppDbContext db = _database.CreateContext();
        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(db, stranger).ChangeStockAsync(id, new StockChangeRequest("in", 5, null)));

        Assert.Equal((10, 0), await ReadStateAsync(id));
    }
}

using Microsoft.Extensions.Options;
using OrderMind.Core.Entities;
using OrderMind.Core.Interfaces;
using OrderMind.Core.Settings;
using OrderMind.Infrastructure.Data;
using OrderMind.Infrastructure.Routes;

namespace OrderMind.Tests.Services;

public class RouteServiceTests
{
    private const string Todo = "Remove Skip after you implement Graph and Dijkstra";

    private class FakeRouteData : IRouteDataSource
    {
        public Dictionary<int, int> Shipped { get; } = new();

        public Task<IReadOnlyDictionary<int, int>> GetShippedOrdersByAreaAsync(int businessId, DateTime fromUtc, DateTime toUtc) =>
            Task.FromResult<IReadOnlyDictionary<int, int>>(Shipped);
    }

    private static RouteService Create(AppDbContext db, FakeRouteData data) =>
        new(db, data, TimeProvider.System, Options.Create(new ReportSettings()));

    [Fact]
    public async Task NoAreas_Returns400()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);

        await TestHelpers.AssertThrowsAppExceptionAsync(
            () => Create(db, new FakeRouteData()).GetTodayRouteAsync(business.Id, null), 400);
    }

    [Fact]
    public async Task UnknownStartArea_Returns404()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        db.Areas.Add(new Area { BusinessId = business.Id, Name = "A" });
        await db.SaveChangesAsync();

        await TestHelpers.AssertThrowsAppExceptionAsync(
            () => Create(db, new FakeRouteData()).GetTodayRouteAsync(business.Id, 9999), 404);
    }

    // A (depot) --2-- B --3-- C ;  A --10-- C ;  D has no roads
    [Fact(Skip = Todo)]
    public async Task VisitsTheNearestStopFirst_AndSumsTheDistance()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var a = new Area { BusinessId = business.Id, Name = "A" };
        var b = new Area { BusinessId = business.Id, Name = "B" };
        var c = new Area { BusinessId = business.Id, Name = "C" };
        db.Areas.AddRange(a, b, c);
        await db.SaveChangesAsync();
        db.AreaLinks.AddRange(
            new AreaLink { FromAreaId = a.Id, ToAreaId = b.Id, DistanceKm = 2 },
            new AreaLink { FromAreaId = b.Id, ToAreaId = c.Id, DistanceKm = 3 },
            new AreaLink { FromAreaId = a.Id, ToAreaId = c.Id, DistanceKm = 10 });
        await db.SaveChangesAsync();
        var data = new FakeRouteData();
        data.Shipped[c.Id] = 1;
        data.Shipped[b.Id] = 2;

        var route = await Create(db, data).GetTodayRouteAsync(business.Id, a.Id);

        Assert.Equal(new[] { "B", "C" }, route.Stops.Select(s => s.AreaName));
        Assert.Equal(5m, route.TotalDistanceKm); // A->B 2, B->C 3 (not A->C 10)
        Assert.Equal(2, route.Stops[0].OrderCount);
    }

    [Fact(Skip = Todo)]
    public async Task AreaWithNoRoads_IsListedAsUnreachable()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var a = new Area { BusinessId = business.Id, Name = "A" };
        var island = new Area { BusinessId = business.Id, Name = "Island" };
        db.Areas.AddRange(a, island);
        await db.SaveChangesAsync();
        var data = new FakeRouteData();
        data.Shipped[island.Id] = 1;

        var route = await Create(db, data).GetTodayRouteAsync(business.Id, a.Id);

        Assert.Empty(route.Stops);
        Assert.Equal(new[] { "Island" }, route.UnreachableAreas);
    }

    [Fact(Skip = Todo)]
    public async Task DepotWithOrders_IsTheFirstStopAtZeroKm()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var a = new Area { BusinessId = business.Id, Name = "A" };
        db.Areas.Add(a);
        await db.SaveChangesAsync();
        var data = new FakeRouteData();
        data.Shipped[a.Id] = 3;

        var route = await Create(db, data).GetTodayRouteAsync(business.Id, a.Id);

        Assert.Single(route.Stops);
        Assert.Equal(0m, route.Stops[0].DistanceFromPreviousKm);
    }
}

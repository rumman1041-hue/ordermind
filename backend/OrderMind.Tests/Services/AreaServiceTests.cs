using OrderMind.Core.Dtos.Areas;
using OrderMind.Infrastructure.Areas;

namespace OrderMind.Tests.Services;

public class AreaServiceTests
{
    [Fact]
    public async Task CreateArea_DuplicateName_Returns409_ButSameNameInAnotherBusinessIsFine()
    {
        using var db = TestHelpers.CreateDb();
        var a = await TestHelpers.AddBusinessAsync(db, "A");
        var b = await TestHelpers.AddBusinessAsync(db, "B");
        var service = new AreaService(db);

        await service.CreateAreaAsync(a.Id, new CreateAreaRequest { Name = "Saddar" });

        await TestHelpers.AssertThrowsAppExceptionAsync(
            () => service.CreateAreaAsync(a.Id, new CreateAreaRequest { Name = " Saddar " }), 409);
        var other = await service.CreateAreaAsync(b.Id, new CreateAreaRequest { Name = "Saddar" });
        Assert.True(other.Id > 0);
    }

    [Fact]
    public async Task CreateLink_Valid_IsSaved_AndShowsInGraph()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var service = new AreaService(db);
        var x = await service.CreateAreaAsync(business.Id, new CreateAreaRequest { Name = "X" });
        var y = await service.CreateAreaAsync(business.Id, new CreateAreaRequest { Name = "Y" });

        await service.CreateLinkAsync(business.Id,
            new CreateAreaLinkRequest { FromAreaId = x.Id, ToAreaId = y.Id, DistanceKm = 4.5m });

        var graph = await service.GetGraphAsync(business.Id);
        Assert.Equal(2, graph.Areas.Count);
        Assert.Single(graph.Links);
        Assert.Equal(4.5m, graph.Links[0].DistanceKm);
    }

    [Fact]
    public async Task CreateLink_ToItself_Returns400()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var service = new AreaService(db);
        var x = await service.CreateAreaAsync(business.Id, new CreateAreaRequest { Name = "X" });

        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.CreateLinkAsync(business.Id,
            new CreateAreaLinkRequest { FromAreaId = x.Id, ToAreaId = x.Id, DistanceKm = 1 }), 400);
    }

    [Fact]
    public async Task CreateLink_MissingOrForeignArea_Returns404()
    {
        using var db = TestHelpers.CreateDb();
        var mine = await TestHelpers.AddBusinessAsync(db, "Mine");
        var other = await TestHelpers.AddBusinessAsync(db, "Other");
        var service = new AreaService(db);
        var x = await service.CreateAreaAsync(mine.Id, new CreateAreaRequest { Name = "X" });
        var foreign = await service.CreateAreaAsync(other.Id, new CreateAreaRequest { Name = "F" });

        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.CreateLinkAsync(mine.Id,
            new CreateAreaLinkRequest { FromAreaId = x.Id, ToAreaId = 9999, DistanceKm = 1 }), 404);
        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.CreateLinkAsync(mine.Id,
            new CreateAreaLinkRequest { FromAreaId = x.Id, ToAreaId = foreign.Id, DistanceKm = 1 }), 404);
    }

    [Fact]
    public async Task CreateLink_SameRoadInReverse_Returns409()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var service = new AreaService(db);
        var x = await service.CreateAreaAsync(business.Id, new CreateAreaRequest { Name = "X" });
        var y = await service.CreateAreaAsync(business.Id, new CreateAreaRequest { Name = "Y" });
        await service.CreateLinkAsync(business.Id, new CreateAreaLinkRequest { FromAreaId = x.Id, ToAreaId = y.Id, DistanceKm = 2 });

        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.CreateLinkAsync(business.Id,
            new CreateAreaLinkRequest { FromAreaId = y.Id, ToAreaId = x.Id, DistanceKm = 3 }), 409);
    }
}

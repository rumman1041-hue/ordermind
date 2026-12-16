using OrderMind.Core.Dtos.Users;
using OrderMind.Core.Entities;
using OrderMind.Infrastructure.Users;

namespace OrderMind.Tests.Services;

public class UserServiceTests
{
    [Fact]
    public async Task CreateStaff_CreatesStaffRole_InTheOwnersBusiness()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var service = new UserService(db);

        var created = await service.CreateStaffAsync(business.Id,
            new CreateStaffRequest { Name = "Bilal", Email = "Bilal@shop.com", Password = "Password1!" });

        Assert.Equal("Staff", created.Role);
        Assert.Equal(business.Id, created.BusinessId);
        Assert.Equal("bilal@shop.com", created.Email);
    }

    [Fact]
    public async Task CreateStaff_DuplicateEmail_Returns409()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        await TestHelpers.AddUserAsync(db, business.Id, "taken@shop.com", UserRole.Staff);
        var service = new UserService(db);

        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.CreateStaffAsync(business.Id,
            new CreateStaffRequest { Name = "X", Email = "taken@shop.com", Password = "Password1!" }), 409);
    }

    [Fact]
    public async Task List_ReturnsOnlyUsersOfThatBusiness()
    {
        using var db = TestHelpers.CreateDb();
        var mine = await TestHelpers.AddBusinessAsync(db, "Mine");
        var other = await TestHelpers.AddBusinessAsync(db, "Other");
        await TestHelpers.AddUserAsync(db, mine.Id, "a@mine.com", UserRole.Owner);
        await TestHelpers.AddUserAsync(db, mine.Id, "b@mine.com", UserRole.Staff);
        await TestHelpers.AddUserAsync(db, other.Id, "c@other.com", UserRole.Owner);
        var service = new UserService(db);

        var result = await service.ListAsync(mine.Id);

        Assert.Equal(2, result.Total);
        Assert.All(result.Items, u => Assert.Equal(mine.Id, u.BusinessId));
    }

    [Fact]
    public async Task Delete_Staff_RemovesThem()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var owner = await TestHelpers.AddUserAsync(db, business.Id, "o@shop.com", UserRole.Owner);
        var staff = await TestHelpers.AddUserAsync(db, business.Id, "s@shop.com", UserRole.Staff);
        var service = new UserService(db);

        await service.DeleteAsync(business.Id, owner.Id, staff.Id);

        Assert.Null(await db.Users.FindAsync(staff.Id));
    }

    [Fact]
    public async Task Delete_YourselfOrAnOwner_IsRefused()
    {
        using var db = TestHelpers.CreateDb();
        var business = await TestHelpers.AddBusinessAsync(db);
        var owner = await TestHelpers.AddUserAsync(db, business.Id, "o@shop.com", UserRole.Owner);
        var secondOwner = await TestHelpers.AddUserAsync(db, business.Id, "o2@shop.com", UserRole.Owner);
        var service = new UserService(db);

        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.DeleteAsync(business.Id, owner.Id, owner.Id), 400);
        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.DeleteAsync(business.Id, owner.Id, secondOwner.Id), 403);
    }

    [Fact]
    public async Task Delete_UserOfAnotherBusiness_Returns404()
    {
        using var db = TestHelpers.CreateDb();
        var mine = await TestHelpers.AddBusinessAsync(db, "Mine");
        var other = await TestHelpers.AddBusinessAsync(db, "Other");
        var owner = await TestHelpers.AddUserAsync(db, mine.Id, "o@mine.com", UserRole.Owner);
        var stranger = await TestHelpers.AddUserAsync(db, other.Id, "s@other.com", UserRole.Staff);
        var service = new UserService(db);

        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.DeleteAsync(mine.Id, owner.Id, stranger.Id), 404);
        Assert.NotNull(await db.Users.FindAsync(stranger.Id));
    }
}

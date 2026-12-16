using OrderMind.Core.Dtos.Auth;
using OrderMind.Core.Entities;
using OrderMind.Infrastructure.Auth;
using Microsoft.EntityFrameworkCore;

namespace OrderMind.Tests.Services;

public class AuthServiceTests
{
    private static RegisterRequest NewRegisterRequest(string email = "owner@shop.com") => new()
    {
        BusinessName = "Ali Traders",
        OwnerName = "Ali",
        Email = email,
        Password = "Password1!"
    };

    [Fact]
    public async Task Register_CreatesBusinessAndOwner_AndReturnsToken()
    {
        using var db = TestHelpers.CreateDb();
        var service = new AuthService(db, new FakeTokenService());

        var response = await service.RegisterAsync(NewRegisterRequest());

        Assert.False(string.IsNullOrEmpty(response.Token));
        Assert.Equal("Owner", response.User.Role);
        Assert.Equal(1, await db.Businesses.CountAsync());
        var owner = await db.Users.SingleAsync();
        Assert.Equal(UserRole.Owner, owner.Role);
        Assert.NotEqual("Password1!", owner.PasswordHash);
    }

    [Fact]
    public async Task Register_SameEmailTwice_Returns409_EvenWithDifferentCase()
    {
        using var db = TestHelpers.CreateDb();
        var service = new AuthService(db, new FakeTokenService());
        await service.RegisterAsync(NewRegisterRequest("owner@shop.com"));

        await TestHelpers.AssertThrowsAppExceptionAsync(
            () => service.RegisterAsync(NewRegisterRequest("OWNER@Shop.com")), 409);
    }

    [Fact]
    public async Task Login_CorrectPassword_ReturnsToken()
    {
        using var db = TestHelpers.CreateDb();
        var service = new AuthService(db, new FakeTokenService());
        await service.RegisterAsync(NewRegisterRequest());

        var response = await service.LoginAsync(new LoginRequest { Email = "Owner@Shop.com", Password = "Password1!" });

        Assert.False(string.IsNullOrEmpty(response.Token));
        Assert.Equal("owner@shop.com", response.User.Email);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        using var db = TestHelpers.CreateDb();
        var service = new AuthService(db, new FakeTokenService());
        await service.RegisterAsync(NewRegisterRequest());

        await TestHelpers.AssertThrowsAppExceptionAsync(
            () => service.LoginAsync(new LoginRequest { Email = "owner@shop.com", Password = "wrong" }), 401);
    }

    [Fact]
    public async Task Login_UnknownEmail_Returns401_WithSameMessage()
    {
        using var db = TestHelpers.CreateDb();
        var service = new AuthService(db, new FakeTokenService());
        await service.RegisterAsync(NewRegisterRequest());

        var wrongPassword = await TestHelpers.AssertThrowsAppExceptionAsync(
            () => service.LoginAsync(new LoginRequest { Email = "owner@shop.com", Password = "wrong" }), 401);
        var unknownEmail = await TestHelpers.AssertThrowsAppExceptionAsync(
            () => service.LoginAsync(new LoginRequest { Email = "nobody@shop.com", Password = "Password1!" }), 401);

        Assert.Equal(wrongPassword.Message, unknownEmail.Message);
    }

    [Fact]
    public async Task GetMe_ReturnsTheUser_AndUnknownIdReturns401()
    {
        using var db = TestHelpers.CreateDb();
        var service = new AuthService(db, new FakeTokenService());
        var registered = await service.RegisterAsync(NewRegisterRequest());

        var me = await service.GetMeAsync(registered.User.Id);
        Assert.Equal(registered.User.Email, me.Email);

        await TestHelpers.AssertThrowsAppExceptionAsync(() => service.GetMeAsync(9999), 401);
    }
}

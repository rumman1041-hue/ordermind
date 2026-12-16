using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Entities;
using OrderMind.Core.Exceptions;
using OrderMind.Core.Interfaces;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Tests;

public static class TestHelpers
{
    /// <summary>A fresh empty in-memory database for each test.</summary>
    public static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    public static async Task<Business> AddBusinessAsync(AppDbContext db, string name = "Shop")
    {
        var business = new Business { Name = name };
        db.Businesses.Add(business);
        await db.SaveChangesAsync();
        return business;
    }

    public static async Task<User> AddUserAsync(AppDbContext db, int businessId, string email, UserRole role, string name = "Someone")
    {
        var user = new User
        {
            BusinessId = businessId,
            Name = name,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password1!"),
            Role = role
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public static async Task<AppException> AssertThrowsAppExceptionAsync(Func<Task> action, int expectedStatus)
    {
        var ex = await Assert.ThrowsAsync<AppException>(action);
        Assert.Equal(expectedStatus, ex.StatusCode);
        return ex;
    }
}

public class FakeTokenService : ITokenService
{
    public string CreateToken(User user) => $"token-for-{user.Id}";
}

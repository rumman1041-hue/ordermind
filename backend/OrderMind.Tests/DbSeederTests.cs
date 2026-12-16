using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Entities;
using OrderMind.Infrastructure.Data;

namespace OrderMind.Tests;

public class DbSeederTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Seed_CreatesBusinessOwnerStaffAndFiveAreas()
    {
        using var db = CreateDb();

        await DbSeeder.SeedAsync(db, "Test@12345");

        Assert.Equal(1, await db.Businesses.CountAsync());
        Assert.Equal(1, await db.Users.CountAsync(u => u.Role == UserRole.Owner));
        Assert.Equal(1, await db.Users.CountAsync(u => u.Role == UserRole.Staff));
        Assert.Equal(5, await db.Areas.CountAsync());
        Assert.True(await db.AreaLinks.AnyAsync());
    }

    [Fact]
    public async Task Seed_StoresHashedPassword_NotPlainText()
    {
        using var db = CreateDb();

        await DbSeeder.SeedAsync(db, "Test@12345");

        var owner = await db.Users.FirstAsync(u => u.Email == DbSeeder.OwnerEmail);
        Assert.NotEqual("Test@12345", owner.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("Test@12345", owner.PasswordHash));
    }

    [Fact]
    public async Task Seed_RunTwice_DoesNotDuplicate()
    {
        using var db = CreateDb();

        await DbSeeder.SeedAsync(db, "Test@12345");
        await DbSeeder.SeedAsync(db, "Test@12345");

        Assert.Equal(1, await db.Businesses.CountAsync());
        Assert.Equal(2, await db.Users.CountAsync());
        Assert.Equal(5, await db.Areas.CountAsync());
    }
}

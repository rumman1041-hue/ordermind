using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Data;

/// <summary>
/// Fills a fresh database with the same test data on every laptop.
/// Safe to run many times: it does nothing if the demo business already exists.
/// Used in Development only (see Program.cs). Never run it against the live server.
/// </summary>
public static class DbSeeder
{
    public const string DemoBusinessName = "Demo Traders";
    public const string OwnerEmail = "owner@ordermind.test";
    public const string StaffEmail = "staff@ordermind.test";

    public static async Task SeedAsync(AppDbContext db, string demoPassword)
    {
        if (await db.Businesses.AnyAsync(b => b.Name == DemoBusinessName))
        {
            return;
        }

        var business = new Business
        {
            Name = DemoBusinessName,
            Phone = "0300-0000000",
            Address = "Demo address, Pakistan",
            CreatedAt = DateTime.UtcNow
        };
        db.Businesses.Add(business);
        await db.SaveChangesAsync(); // gives business.Id

        await SeedUsersAsync(db, business, demoPassword);
        await SeedAreasAsync(db, business);

        // TODO (after Mehreen's Products + Customers tables are merged into develop):
        //   await SeedProductsAsync(db, business);   // 30 products
        //   await SeedCustomersAsync(db, business);  // 10 customers, each with an AreaId from the areas above
        // Add those methods in their own files (e.g. DbSeeder.Products.cs) and call them here.
    }

    private static async Task SeedUsersAsync(AppDbContext db, Business business, string password)
    {
        // One hash is enough for both demo accounts.
        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        db.Users.AddRange(
            new User
            {
                BusinessId = business.Id,
                Name = "Demo Owner",
                Email = OwnerEmail,
                PasswordHash = hash,
                Role = UserRole.Owner
            },
            new User
            {
                BusinessId = business.Id,
                Name = "Demo Staff",
                Email = StaffEmail,
                PasswordHash = hash,
                Role = UserRole.Staff
            });

        await db.SaveChangesAsync();
    }

    private static async Task SeedAreasAsync(AppDbContext db, Business business)
    {
        var names = new[] { "Saddar", "Clifton", "Gulshan", "Korangi", "North Nazimabad" };
        var areas = names.Select(n => new Area { BusinessId = business.Id, Name = n }).ToList();
        db.Areas.AddRange(areas);
        await db.SaveChangesAsync(); // gives each area an Id

        Area Get(string name) => areas.First(a => a.Name == name);

        // Roads between areas (distance in km). Each road is stored once; Dijkstra will treat it as two-way.
        var links = new (string FromName, string ToName, decimal Km)[]
        {
            ("Saddar", "Clifton", 6.5m),
            ("Saddar", "Gulshan", 12.0m),
            ("Saddar", "Korangi", 14.0m),
            ("Clifton", "Gulshan", 16.0m),
            ("Gulshan", "North Nazimabad", 7.5m),
            ("Gulshan", "Korangi", 11.0m),
            ("Saddar", "North Nazimabad", 13.0m)
        };

        foreach (var (fromName, toName, km) in links)
        {
            db.AreaLinks.Add(new AreaLink
            {
                FromAreaId = Get(fromName).Id,
                ToAreaId = Get(toName).Id,
                DistanceKm = km
            });
        }

        await db.SaveChangesAsync();
    }
}

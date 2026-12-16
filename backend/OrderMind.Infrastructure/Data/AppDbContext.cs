using Microsoft.EntityFrameworkCore;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Data;

/// <summary>
/// The single DbContext for the whole app.
/// Teammates: add your own DbSet properties below the marked line and put your entity
/// configuration in a separate class (IEntityTypeConfiguration) so we do not edit the same lines.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // ---- Rumman: Auth, users, areas ----
    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<AreaLink> AreaLinks => Set<AreaLink>();

    // ---- Mehreen: add Products, StockMovements, Customers here ----
    // ---- Abeera: add Orders, OrderItems, OrderStatusHistory here ----
    // ---- Momina: add Invoices, AiParseLogs here ----

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Picks up every IEntityTypeConfiguration<T> class in this project,
        // so each teammate can add their own configuration file.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

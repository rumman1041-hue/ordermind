// File: backend/OrderMind.Infrastructure/Data/Configurations/ProductConfiguration.cs
// Owner: Mehreen
// Tells EF Core how to build the Products table in SQL Server
// (column sizes, money format, indexes). Kept in its own file so you never
// need to edit Rumman's DbContext for column rules.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products");
        b.HasKey(p => p.Id);

        b.Property(p => p.Name).IsRequired().HasMaxLength(150);
        b.Property(p => p.Sku).HasMaxLength(50);
        b.Property(p => p.Aliases).HasMaxLength(500);
        b.Property(p => p.Unit).IsRequired().HasMaxLength(20);

        // Project rule: money is decimal(18,2).
        b.Property(p => p.Price).HasColumnType("decimal(18,2)");

        b.Property(p => p.RowVersion).IsRowVersion();

        // Fast search by name inside one business.
        b.HasIndex(p => new { p.BusinessId, p.Name });

        // SKU must be unique inside a business, but many products may have no SKU.
        b.HasIndex(p => new { p.BusinessId, p.Sku })
         .IsUnique()
         .HasFilter("[Sku] IS NOT NULL");

        // Database-level safety net: stock and prices can never be negative.
        b.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Products_StockQty", "[StockQty] >= 0");
            t.HasCheckConstraint("CK_Products_MinStock", "[MinStock] >= 0");
            t.HasCheckConstraint("CK_Products_Price", "[Price] > 0");
        });
    }
}

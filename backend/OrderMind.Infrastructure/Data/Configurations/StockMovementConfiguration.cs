// File: backend/OrderMind.Infrastructure/Data/Configurations/StockMovementConfiguration.cs
// Owner: Mehreen

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Data.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> b)
    {
        b.ToTable("StockMovements", t =>
        {
            t.HasCheckConstraint("CK_StockMovements_Quantity", "[Quantity] > 0");
            t.HasCheckConstraint("CK_StockMovements_BalanceAfter", "[BalanceAfter] >= 0");
        });
        b.HasKey(m => m.Id);

        // Save the enum as readable text ("StockIn") instead of a number (0).
        b.Property(m => m.Type).HasConversion<string>().HasMaxLength(20);
        b.Property(m => m.Note).HasMaxLength(250);

        // Restrict: a product that has history cannot be hard-deleted by accident.
        b.HasOne(m => m.Product)
         .WithMany(p => p.StockMovements)
         .HasForeignKey(m => m.ProductId)
         .OnDelete(DeleteBehavior.Restrict);

        // GET /api/products/{id}/movements (Sprint 4) reads newest first.
        b.HasIndex(m => new { m.ProductId, m.CreatedAt });
        b.HasIndex(m => m.BusinessId);
    }
}

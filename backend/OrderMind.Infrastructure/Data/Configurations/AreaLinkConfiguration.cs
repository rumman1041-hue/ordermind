using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Data.Configurations;

public class AreaLinkConfiguration : IEntityTypeConfiguration<AreaLink>
{
    public void Configure(EntityTypeBuilder<AreaLink> builder)
    {
        builder.ToTable("AreaLinks");
        builder.HasKey(l => new { l.FromAreaId, l.ToAreaId });
        builder.Property(l => l.DistanceKm).HasColumnType("decimal(18,2)");

        // Restrict (not Cascade): SQL Server refuses two cascade paths to the same table.
        // Services must delete a link before deleting its area.
        builder.HasOne(l => l.FromArea)
               .WithMany()
               .HasForeignKey(l => l.FromAreaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.ToArea)
               .WithMany()
               .HasForeignKey(l => l.ToAreaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

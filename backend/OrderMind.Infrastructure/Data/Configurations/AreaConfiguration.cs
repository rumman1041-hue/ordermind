using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Data.Configurations;

public class AreaConfiguration : IEntityTypeConfiguration<Area>
{
    public void Configure(EntityTypeBuilder<Area> builder)
    {
        builder.ToTable("Areas");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(150);

        // An area name is unique inside one business.
        builder.HasIndex(a => new { a.BusinessId, a.Name }).IsUnique();

        builder.HasOne(a => a.Business)
               .WithMany(b => b.Areas)
               .HasForeignKey(a => a.BusinessId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

// File: backend/OrderMind.Infrastructure/Data/Configurations/CustomerConfiguration.cs
// Owner: Mehreen

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.ToTable("Customers");
        b.HasKey(c => c.Id);

        b.Property(c => c.Name).IsRequired().HasMaxLength(120);
        b.Property(c => c.ShopName).HasMaxLength(150);
        b.Property(c => c.Phone).IsRequired().HasMaxLength(15);
        b.Property(c => c.Address).HasMaxLength(300);
        b.Property(c => c.Notes).HasMaxLength(500);

        // One phone number = one customer inside a business.
        // Momina's "customer lookup by phone" depends on this.
        b.HasIndex(c => new { c.BusinessId, c.Phone }).IsUnique();
        b.HasIndex(c => new { c.BusinessId, c.Name });
    }
}

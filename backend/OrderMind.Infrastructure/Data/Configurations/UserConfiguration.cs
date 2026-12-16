using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderMind.Core.Entities;

namespace OrderMind.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Name).IsRequired().HasMaxLength(150);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(100);

        // Role is saved as text ("Owner" / "Staff") so the table is readable in SQL Server.
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20).IsRequired();

        // Login is by email, so an email can only exist once in the whole system.
        builder.HasIndex(u => u.Email).IsUnique();

        builder.HasOne(u => u.Business)
               .WithMany(b => b.Users)
               .HasForeignKey(u => u.BusinessId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class OrderConfigurations : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasMany(o=>o.Items)
               .WithOne()
               .OnDelete(DeleteBehavior.Cascade);

        builder.Property(o => o.SubTotal).HasColumnType("decimal(8, 2)");

        builder.OwnsOne(o => o.ShipToAddress, address =>
        {
            address.Property(x => x.City).HasColumnName("City").HasMaxLength(50);
            address.Property(x => x.Street).HasColumnName("Street").HasMaxLength(50);
            address.Property(x => x.Country).HasColumnName("Country").HasMaxLength(50);
            address.Property(x => x.FirstName).HasColumnName("First Name").HasMaxLength(50);
            address.Property(x => x.LastName).HasColumnName("Last Name").HasMaxLength(50);
        });

        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);    
    }
}

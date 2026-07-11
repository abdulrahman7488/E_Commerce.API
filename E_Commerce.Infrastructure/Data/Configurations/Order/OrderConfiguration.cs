using E_Commerce.Domain.Entities.OrderAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace E_Commerce.Infrastructure.Data.Configurations.OrderConfig;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.SubTotal).HasColumnType("decimal(8,2)");
        builder.Ignore(o => o.Total);

        builder.OwnsOne(o => o.ShippingAddress, a =>
        {
            a.Property(x => x.FirstName).HasMaxLength(50);
            a.Property(x => x.LastName).HasMaxLength(50);
            a.Property(x => x.Street).HasMaxLength(50);
            a.Property(x => x.City).HasMaxLength(50);
            a.Property(x => x.Country).HasMaxLength(50);
        });

        builder.Property(o => o.Status)
               .HasConversion(
                   s => s.ToString(),
                   s => (OrderStatus)Enum.Parse(typeof(OrderStatus), s));

        builder.HasOne(o => o.DeliveryMethod)
               .WithMany()
               .HasForeignKey(o => o.DeliveryMethodId);
    }
}

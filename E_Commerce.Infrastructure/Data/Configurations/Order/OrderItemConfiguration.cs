using E_Commerce.Domain.Entities.OrderAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations.OrderConfig;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(i => i.Price).HasColumnType("decimal(8,2)");

        builder.OwnsOne(i => i.ProductItemOrdered, p =>
        {
            p.Property(x => x.ProductName).HasMaxLength(100);
            p.Property(x => x.PictureUrl).HasMaxLength(200);
        });
    }
}

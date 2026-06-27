using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.Description)
               .IsRequired()
               .HasMaxLength(500);

        builder.Property(p => p.PictureUrl)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(p => p.Price)
               .HasColumnType("decimal(18,2)");

        builder.HasOne(p => p.Brand)
               .WithMany()
               .HasForeignKey(p => p.BrandId);

        builder.HasOne(p => p.Type)
               .WithMany()
               .HasForeignKey(p => p.TypeId);
    }
}

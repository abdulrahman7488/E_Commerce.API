using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderAggregate;
using E_Commerce.Infrastructure.Data.Configurations;
using E_Commerce.Infrastructure.Data.Configurations.OrderConfig;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Data;

public class StoreDbContext : DbContext
{
    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }

    public DbSet<Product>        Products        => Set<Product>();
    public DbSet<ProductBrand>   ProductBrands   => Set<ProductBrand>();
    public DbSet<ProductType>    ProductTypes    => Set<ProductType>();
    public DbSet<Order>          Orders          => Set<Order>();
    public DbSet<OrderItem>      OrderItems      => Set<OrderItem>();
    public DbSet<DeliveryMethod> DeliveryMethods => Set<DeliveryMethod>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new ProductBrandConfiguration());
        modelBuilder.ApplyConfiguration(new ProductTypeConfiguration());
        modelBuilder.ApplyConfiguration(new DeliveryMethodConfiguration());
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderItemConfiguration());
    }
}

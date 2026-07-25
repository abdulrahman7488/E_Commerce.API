using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderAggregate;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace E_Commerce.Infrastructure.Data.Seeding;

public static class StoreDbContextSeed
{
    public static async Task SeedAsync(StoreDbContext dbContext)
    {
        var basePath = Path.Combine(Directory.GetCurrentDirectory(),
            "../E_Commerce.Infrastructure/Data/Seeding");

        if (!dbContext.ProductBrands.Any())
        {
            var brandsJson = await File.ReadAllTextAsync(Path.Combine(basePath, "brands.json"));
            var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsJson);
            if (brands is not null)
            {
                await dbContext.ProductBrands.AddRangeAsync(brands);
                await dbContext.SaveChangesAsync();
            }
        }

        if (!dbContext.ProductTypes.Any())
        {
            var typesJson = await File.ReadAllTextAsync(Path.Combine(basePath, "types.json"));
            var types = JsonSerializer.Deserialize<List<ProductType>>(typesJson);
            if (types is not null)
            {
                await dbContext.ProductTypes.AddRangeAsync(types);
                await dbContext.SaveChangesAsync();
            }
        }

        if (!dbContext.Products.Any())
        {
            var productsJson = await File.ReadAllTextAsync(Path.Combine(basePath, "products.json"));
            var products = JsonSerializer.Deserialize<List<Product>>(productsJson);
            if (products is not null)
            {
                await dbContext.Products.AddRangeAsync(products);
                await dbContext.SaveChangesAsync();
            }
        }

        if (!dbContext.DeliveryMethods.Any())
        {
            var deliveryJson = await File.ReadAllTextAsync(Path.Combine(basePath, "delivery.json"));
            var deliveries = JsonSerializer.Deserialize<List<DeliveryMethod>>(
                deliveryJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (deliveries is not null)
            {
                await dbContext.DeliveryMethods.AddRangeAsync(deliveries);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}

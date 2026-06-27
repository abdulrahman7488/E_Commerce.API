using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using StackExchange.Redis;
using System.Text.Json;

namespace E_Commerce.Infrastructure.Repositories;

public class BasketRepository : IBasketRepository
{
    private readonly IDatabase _database;

    public BasketRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task<CustomerBasket?> GetBasketAsync(string basketId)
    {
        var data = await _database.StringGetAsync(basketId);
        return data.IsNullOrEmpty ? null : JsonSerializer.Deserialize<CustomerBasket>(data!);
    }

    public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? ttl = null)
    {
        var json = JsonSerializer.Serialize(basket);
        var saved = await _database.StringSetAsync(basket.Id, json, ttl ?? TimeSpan.FromDays(1));
        return saved ? await GetBasketAsync(basket.Id) : null;
    }

    public async Task<bool> DeleteBasketAsync(string basketId)
        => await _database.KeyDeleteAsync(basketId);
}

using E_Commerce.Application.DTOs;

namespace E_Commerce.Application.Services.Interfaces;

public interface IBasketService
{
    Task<CustomerBasketDto?> GetBasketAsync(string basketId);
    Task<CustomerBasketDto?> CreateOrUpdateBasketAsync(CustomerBasketDto basket);
    Task<bool> DeleteBasketAsync(string basketId);
}

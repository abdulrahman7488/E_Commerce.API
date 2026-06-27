using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.Services.Interfaces;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services.Implementations;

public class BasketService : IBasketService
{
    private readonly IBasketRepository _basketRepository;
    private readonly IMapper _mapper;

    public BasketService(IBasketRepository basketRepository, IMapper mapper)
    {
        _basketRepository = basketRepository;
        _mapper = mapper;
    }

    public async Task<CustomerBasketDto?> GetBasketAsync(string basketId)
    {
        var basket = await _basketRepository.GetBasketAsync(basketId);
        return basket is null ? null : _mapper.Map<CustomerBasketDto>(basket);
    }

    public async Task<CustomerBasketDto?> CreateOrUpdateBasketAsync(CustomerBasketDto basketDto)
    {
        var basket = _mapper.Map<CustomerBasket>(basketDto);
        var result = await _basketRepository.CreateOrUpdateBasketAsync(basket, TimeSpan.FromDays(1));
        return result is null ? null : _mapper.Map<CustomerBasketDto>(result);
    }

    public async Task<bool> DeleteBasketAsync(string basketId)
        => await _basketRepository.DeleteBasketAsync(basketId);
}

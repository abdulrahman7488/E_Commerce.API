using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderAggregate;

namespace E_Commerce.Application.Helpers;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Products
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.ProductBrand, o => o.MapFrom(s => s.Brand != null ? s.Brand.Name : string.Empty))
            .ForMember(d => d.ProductType,  o => o.MapFrom(s => s.Type  != null ? s.Type.Name  : string.Empty))
            .ForMember(d => d.PictureUrl,   o => o.MapFrom<PictureUrlResolver>());

        CreateMap<ProductBrand, BrandDto>();
        CreateMap<ProductType,  TypeDto>();

        // Basket
        CreateMap<CustomerBasketDto, CustomerBasket>().ReverseMap();
        CreateMap<BasketItemDto, BasketItem>().ReverseMap();

        // Identity
        CreateMap<Address, AddressDto>().ReverseMap();

        // Orders
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod != null ? s.DeliveryMethod.ShortName : string.Empty))
            .ForMember(d => d.Status,         o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Total,          o => o.MapFrom(s => s.Total));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.ProductId,   o => o.MapFrom(s => s.ProductItemOrdered.ProductId))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.ProductItemOrdered.ProductName))
            .ForMember(d => d.PictureUrl,  o => o.MapFrom(s => s.ProductItemOrdered.PictureUrl));

        CreateMap<OrderAddress,    OrderAddressDto>().ReverseMap();
        CreateMap<DeliveryMethod,  DeliveryMethodDto>();
    }
}

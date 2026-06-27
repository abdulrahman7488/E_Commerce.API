using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Entities;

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
        CreateMap<ProductType, TypeDto>();

        // Basket
        CreateMap<CustomerBasketDto, CustomerBasket>().ReverseMap();
        CreateMap<BasketItemDto, BasketItem>().ReverseMap();

        // Identity
        CreateMap<Address, AddressDto>().ReverseMap();
    }
}

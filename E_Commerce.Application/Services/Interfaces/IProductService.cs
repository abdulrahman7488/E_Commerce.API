using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Specifications;

namespace E_Commerce.Application.Services.Interfaces;

public interface IProductService
{
    Task<PaginationDto<ProductDto>> GetAllProductsAsync(ProductSpecParams specParams);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
    Task<IEnumerable<TypeDto>> GetAllTypesAsync();
}

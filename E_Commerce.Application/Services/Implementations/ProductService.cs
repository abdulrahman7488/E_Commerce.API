using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.Services.Interfaces;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Specifications;

namespace E_Commerce.Application.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginationDto<ProductDto>> GetAllProductsAsync(ProductSpecParams specParams)
    {
        var repo = _unitOfWork.GetRepository<Product, int>();

        // Spec with includes + filter + sort + pagination
        var spec = new ProductWithBrandAndTypeSpecification(specParams);
        var products = await repo.GetAllWithSpecAsync(spec);

        // Count spec (same filters, no pagination)
        var countSpec = new ProductCountSpecification(specParams);
        var totalCount = await repo.CountAsync(countSpec);

        var productDtos = _mapper.Map<IEnumerable<ProductDto>>(products);

        return new PaginationDto<ProductDto>(
            specParams.PageIndex,
            specParams.PageSize,
            totalCount,
            productDtos);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var repo = _unitOfWork.GetRepository<Product, int>();
        var spec = new ProductWithBrandAndTypeSpecification(id);
        var product = await repo.GetEntityWithSpecAsync(spec);
        return product is null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
    {
        var repo = _unitOfWork.GetRepository<ProductBrand, int>();
        var brands = await repo.GetAllAsync();
        return _mapper.Map<IEnumerable<BrandDto>>(brands);
    }

    public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
    {
        var repo = _unitOfWork.GetRepository<ProductType, int>();
        var types = await repo.GetAllAsync();
        return _mapper.Map<IEnumerable<TypeDto>>(types);
    }
}

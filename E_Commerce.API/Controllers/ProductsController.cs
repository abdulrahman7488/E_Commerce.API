using E_Commerce.API.ActionFilters;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.Services.Interfaces;
using E_Commerce.Domain.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
        => _productService = productService;

    [HttpGet]
    [Cached(60)]
    public async Task<ActionResult<PaginationDto<ProductDto>>> GetAllProducts(
        [FromQuery] ProductSpecParams specParams)
        => Ok(await _productService.GetAllProductsAsync(specParams));

    [HttpGet("{id:int}")]
    [Cached(60)]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        return product is null ? NotFound($"Product with id {id} not found.") : Ok(product);
    }

    [HttpGet("brands")]
    [Cached(300)]
    public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
        => Ok(await _productService.GetAllBrandsAsync());

    [HttpGet("types")]
    [Cached(300)]
    public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        => Ok(await _productService.GetAllTypesAsync());
}

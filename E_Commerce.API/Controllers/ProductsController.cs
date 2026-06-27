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
    {
        _productService = productService;
    }

    // GET /api/products?pageIndex=1&pageSize=5&brandId=1&typeId=2&sort=priceAsc&search=boot
    [HttpGet]
    [ProducesResponseType(typeof(PaginationDto<ProductDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginationDto<ProductDto>>> GetAllProducts(
        [FromQuery] ProductSpecParams specParams)
    {
        var result = await _productService.GetAllProductsAsync(specParams);
        return Ok(result);
    }

    // GET /api/products/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product is null)
            return NotFound($"Product with id {id} was not found.");
        return Ok(product);
    }

    // GET /api/products/brands
    [HttpGet("brands")]
    [ProducesResponseType(typeof(IEnumerable<BrandDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
        => Ok(await _productService.GetAllBrandsAsync());

    // GET /api/products/types
    [HttpGet("types")]
    [ProducesResponseType(typeof(IEnumerable<TypeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        => Ok(await _productService.GetAllTypesAsync());
}

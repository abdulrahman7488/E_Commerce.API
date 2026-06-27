using E_Commerce.Application.DTOs;
using E_Commerce.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BasketsController : ControllerBase
{
    private readonly IBasketService _basketService;

    public BasketsController(IBasketService basketService)
    {
        _basketService = basketService;
    }

    // GET /api/Baskets?id={id}
    [HttpGet]
    [ProducesResponseType(typeof(CustomerBasketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerBasketDto>> GetBasket(string id)
    {
        var basket = await _basketService.GetBasketAsync(id);
        return basket is null
            ? NotFound($"Basket with id '{id}' not found.")
            : Ok(basket);
    }

    // POST /api/Baskets
    [HttpPost]
    [ProducesResponseType(typeof(CustomerBasketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdateBasket(
        [FromBody] CustomerBasketDto basket)
    {
        var result = await _basketService.CreateOrUpdateBasketAsync(basket);
        return result is null
            ? BadRequest("Failed to create or update basket.")
            : Ok(result);
    }

    // DELETE /api/Baskets/{id}
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<bool>> DeleteBasket(string id)
    {
        var result = await _basketService.DeleteBasketAsync(id);
        return result ? Ok(true) : BadRequest("Failed to delete basket.");
    }
}

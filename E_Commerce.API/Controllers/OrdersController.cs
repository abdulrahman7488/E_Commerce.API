using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.OrderAggregate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;

    public OrdersController(IOrderService orderService, IMapper mapper)
    {
        _orderService = orderService;
        _mapper = mapper;
    }

    // POST /api/Orders
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email is null) return Unauthorized();

        var address = _mapper.Map<OrderAddress>(createOrderDto.ShippingAddress);

        var order = await _orderService.CreateOrderAsync(
            email,
            createOrderDto.BasketId,
            createOrderDto.DeliveryMethodId,
            address);

        if (order is null) return BadRequest("Failed to create order.");

        return Ok(_mapper.Map<OrderDto>(order));
    }

    // GET /api/Orders
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersForUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email is null) return Unauthorized();

        var orders = await _orderService.GetOrdersForUserAsync(email);
        return Ok(_mapper.Map<IEnumerable<OrderDto>>(orders));
    }

    // GET /api/Orders/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetOrderById(int id)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (email is null) return Unauthorized();

        var order = await _orderService.GetOrderByIdAsync(id, email);
        if (order is null) return NotFound($"Order with id {id} not found.");

        return Ok(_mapper.Map<OrderDto>(order));
    }

    // GET /api/Orders/deliveryMethods
    [HttpGet("deliveryMethods")]
    [ProducesResponseType(typeof(IEnumerable<DeliveryMethodDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DeliveryMethodDto>>> GetDeliveryMethods()
    {
        var methods = await _orderService.GetDeliveryMethodsAsync();
        return Ok(_mapper.Map<IEnumerable<DeliveryMethodDto>>(methods));
    }
}

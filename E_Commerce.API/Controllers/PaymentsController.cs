using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IMapper         _mapper;
    private readonly IConfiguration  _config;

    public PaymentsController(
        IPaymentService paymentService,
        IMapper mapper,
        IConfiguration config)
    {
        _paymentService = paymentService;
        _mapper         = mapper;
        _config         = config;
    }

    // POST /api/Payments/{basketId}
    [Authorize]
    [HttpPost("{basketId}")]
    [ProducesResponseType(typeof(CustomerBasketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntent(string basketId)
    {
        var basket = await _paymentService.CreateOrUpdatePaymentIntent(basketId);
        if (basket is null) return BadRequest("Basket not found.");
        return Ok(_mapper.Map<CustomerBasketDto>(basket));
    }

    // POST /api/Payments/webhook
    [HttpPost("webhook")]
    public async Task<IActionResult> StripeWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                Request.Headers["Stripe-Signature"],
                _config["Stripe:WebhookSecret"]);

            switch (stripeEvent.Type)
            {
                case EventTypes.PaymentIntentSucceeded:
                    var succeededIntent = stripeEvent.Data.Object as PaymentIntent;
                    if (succeededIntent is not null)
                        await _paymentService.PaymentSucceeded(succeededIntent.Id);
                    break;

                case EventTypes.PaymentIntentPaymentFailed:
                    var failedIntent = stripeEvent.Data.Object as PaymentIntent;
                    if (failedIntent is not null)
                        await _paymentService.PaymentFailed(failedIntent.Id);
                    break;
            }

            return Ok();
        }
        catch (StripeException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

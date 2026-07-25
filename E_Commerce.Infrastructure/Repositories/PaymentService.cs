using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderAggregate;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stripe;
using Product = E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Infrastructure.Repositories;

public class PaymentService : IPaymentService
{
    private readonly IBasketRepository _basketRepository;
    private readonly IUnitOfWork       _unitOfWork;
    private readonly StoreDbContext    _dbContext;

    public PaymentService(
        IBasketRepository basketRepository,
        IUnitOfWork unitOfWork,
        IConfiguration config,
        StoreDbContext dbContext)
    {
        _basketRepository = basketRepository;
        _unitOfWork       = unitOfWork;
        _dbContext        = dbContext;
        StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
    }

    public async Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId)
    {
        // 1. Get Basket
        var basket = await _basketRepository.GetBasketAsync(basketId);
        if (basket is null) return null;

        // 2. Get Delivery Cost
        var deliveryCost = 0m;
        if (basket.DeliveryMethodId.HasValue)
        {
            var deliveryMethod = await _unitOfWork
                .GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(basket.DeliveryMethodId.Value);
            deliveryCost = deliveryMethod?.Price ?? 0;
        }

        // 3. Recalculate item prices from DB (don't trust client prices)
        foreach (var item in basket.Items)
        {
            var product = await _unitOfWork
                .GetRepository<Product, int>()
                .GetByIdAsync(item.Id);

            if (product is not null && item.Price != product.Price)
                item.Price = product.Price;
        }

        // 4. Calculate total in cents
        var subTotal = basket.Items.Sum(i => i.Price * i.Quantity);
        var total    = (long)((subTotal + deliveryCost) * 100);

        var service = new PaymentIntentService();

        if (string.IsNullOrEmpty(basket.PaymentIntentId))
        {
            // Create new PaymentIntent
            var options = new PaymentIntentCreateOptions
            {
                Amount             = total,
                Currency           = "usd",
                PaymentMethodTypes = new List<string> { "card" }
            };
            var intent             = await service.CreateAsync(options);
            basket.PaymentIntentId = intent.Id;
            basket.ClientSecret    = intent.ClientSecret;
        }
        else
        {
            // Update existing PaymentIntent
            var options = new PaymentIntentUpdateOptions { Amount = total };
            await service.UpdateAsync(basket.PaymentIntentId, options);
        }

        // 5. Save updated basket to Redis
        await _basketRepository.CreateOrUpdateBasketAsync(basket);

        return basket;
    }

    public async Task PaymentSucceeded(string paymentIntentId)
    {
        var order = await _dbContext.Orders
            .FirstOrDefaultAsync(o => o.PaymentIntentId == paymentIntentId);

        if (order is not null)
        {
            order.Status = OrderStatus.PaymentReceived;
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task PaymentFailed(string paymentIntentId)
    {
        var order = await _dbContext.Orders
            .FirstOrDefaultAsync(o => o.PaymentIntentId == paymentIntentId);

        if (order is not null)
        {
            order.Status = OrderStatus.PaymentFailed;
            await _dbContext.SaveChangesAsync();
        }
    }
}

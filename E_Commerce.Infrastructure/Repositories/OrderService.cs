using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.OrderAggregate;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBasketRepository _basketRepository;
    private readonly StoreDbContext _dbContext;

    public OrderService(
        IUnitOfWork unitOfWork,
        IBasketRepository basketRepository,
        StoreDbContext dbContext)
    {
        _unitOfWork = unitOfWork;
        _basketRepository = basketRepository;
        _dbContext = dbContext;
    }

    public async Task<Order?> CreateOrderAsync(
        string userEmail,
        string basketId,
        int deliveryMethodId,
        OrderAddress shippingAddress)
    {
        // 1. Get Basket
        var basket = await _basketRepository.GetBasketAsync(basketId);
        if (basket is null) return null;

        // 2. Create Order Items
        var orderItems = new List<OrderItem>();
        foreach (var item in basket.Items)
        {
            var product = await _unitOfWork
                .GetRepository<Domain.Entities.Product, int>()
                .GetByIdAsync(item.Id);

            if (product is null) continue;

            orderItems.Add(new OrderItem
            {
                ProductItemOrdered = new ProductItemOrdered
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    PictureUrl = product.PictureUrl
                },
                Price = product.Price,
                Quantity = item.Quantity
            });
        }

        // 3. Get Delivery Method
        var deliveryMethod = await _unitOfWork
            .GetRepository<DeliveryMethod, int>()
            .GetByIdAsync(deliveryMethodId);
        if (deliveryMethod is null) return null;

        // 4. Calculate SubTotal
        var subTotal = orderItems.Sum(i => i.Price * i.Quantity);

        // 5. Create & Save Order
        var order = new Order
        {
            UserEmail = userEmail,
            ShippingAddress = shippingAddress,
            DeliveryMethodId = deliveryMethodId,
            DeliveryMethod = deliveryMethod,
            Items = orderItems,
            SubTotal = subTotal,
            PaymentIntentId = basket.PaymentIntentId   // ← من الـ Basket
        };

        _unitOfWork.GetRepository<Order, int>().Add(order);
        await _unitOfWork.SaveChangesAsync();

        return order;
    }

    public async Task<IEnumerable<Order>> GetOrdersForUserAsync(string userEmail)
        => await _dbContext.Orders
            .Include(o => o.Items)
            .Include(o => o.DeliveryMethod)
            .Where(o => o.UserEmail == userEmail)
            .ToListAsync();

    public async Task<Order?> GetOrderByIdAsync(int orderId, string userEmail)
        => await _dbContext.Orders
            .Include(o => o.Items)
            .Include(o => o.DeliveryMethod)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserEmail == userEmail);

    public async Task<IEnumerable<DeliveryMethod>> GetDeliveryMethodsAsync()
        => await _unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
}

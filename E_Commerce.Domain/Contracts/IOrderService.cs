using E_Commerce.Domain.Entities.OrderAggregate;

namespace E_Commerce.Domain.Contracts;

public interface IOrderService
{
    Task<Order?> CreateOrderAsync(
        string userEmail,
        string basketId,
        int deliveryMethodId,
        OrderAddress shippingAddress);

    Task<IEnumerable<Order>> GetOrdersForUserAsync(string userEmail);
    Task<Order?> GetOrderByIdAsync(int orderId, string userEmail);
    Task<IEnumerable<DeliveryMethod>> GetDeliveryMethodsAsync();
}

using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Contracts;

public interface IPaymentService
{
    Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId);
    Task PaymentSucceeded(string paymentIntentId);
    Task PaymentFailed(string paymentIntentId);
}

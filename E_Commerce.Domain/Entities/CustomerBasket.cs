namespace E_Commerce.Domain.Entities;

public class CustomerBasket
{
    public string Id { get; set; } = string.Empty;
    public ICollection<BasketItem> Items { get; set; } = new List<BasketItem>();
    public int? DeliveryMethodId { get; set; }
    public string? PaymentIntentId { get; set; }
    public string? ClientSecret { get; set; }

    public CustomerBasket() { }

    public CustomerBasket(string id)
    {
        Id = id;
    }
}

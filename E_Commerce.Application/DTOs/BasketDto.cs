namespace E_Commerce.Application.DTOs;

public class CustomerBasketDto
{
    public string Id { get; set; } = string.Empty;
    public ICollection<BasketItemDto> Items { get; set; } = new List<BasketItemDto>();
    public int? DeliveryMethodId { get; set; }
    public string? PaymentIntentId { get; set; }
    public string? ClientSecret { get; set; }
}

public class BasketItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PictureUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

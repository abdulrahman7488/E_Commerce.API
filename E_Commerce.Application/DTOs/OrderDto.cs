namespace E_Commerce.Application.DTOs;

public class OrderDto
{
    public int            Id              { get; set; }
    public string         UserEmail       { get; set; } = string.Empty;
    public DateTimeOffset OrderDate       { get; set; }
    public string         Status          { get; set; } = string.Empty;
    public OrderAddressDto ShippingAddress { get; set; } = null!;
    public string         DeliveryMethod  { get; set; } = string.Empty;
    public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    public decimal        SubTotal        { get; set; }
    public decimal        Total           { get; set; }
}

public class OrderItemDto
{
    public int     ProductId   { get; set; }
    public string  ProductName { get; set; } = string.Empty;
    public string  PictureUrl  { get; set; } = string.Empty;
    public decimal Price       { get; set; }
    public int     Quantity    { get; set; }
}

public class OrderAddressDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName  { get; set; } = string.Empty;
    public string Street    { get; set; } = string.Empty;
    public string City      { get; set; } = string.Empty;
    public string Country   { get; set; } = string.Empty;
}

public class CreateOrderDto
{
    public string         BasketId         { get; set; } = string.Empty;
    public int            DeliveryMethodId { get; set; }
    public OrderAddressDto ShippingAddress { get; set; } = null!;
}

public class DeliveryMethodDto
{
    public int     Id           { get; set; }
    public string  ShortName    { get; set; } = string.Empty;
    public string  Description  { get; set; } = string.Empty;
    public string  DeliveryTime { get; set; } = string.Empty;
    public decimal Price        { get; set; }
}

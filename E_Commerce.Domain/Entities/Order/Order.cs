namespace E_Commerce.Domain.Entities.OrderAggregate;

public class Order : BaseEntity<int>
{
    public string          UserEmail       { get; set; } = string.Empty;
    public DateTimeOffset  OrderDate       { get; set; } = DateTimeOffset.Now;
    public OrderStatus     Status          { get; set; } = OrderStatus.Pending;
    public OrderAddress    ShippingAddress { get; set; } = null!;
    public int             DeliveryMethodId { get; set; }
    public DeliveryMethod? DeliveryMethod  { get; set; }
    public ICollection<OrderItem> Items    { get; set; } = new List<OrderItem>();
    public decimal         SubTotal        { get; set; }
    public decimal         Total           => SubTotal + (DeliveryMethod?.Price ?? 0);
}

namespace E_Commerce.Domain.Entities.OrderAggregate;

public class OrderItem : BaseEntity<int>
{
    public ProductItemOrdered ProductItemOrdered { get; set; } = null!;
    public decimal Price    { get; set; }
    public int     Quantity { get; set; }
}

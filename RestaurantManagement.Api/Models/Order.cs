namespace RestaurantManagement.Api.Models;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public int? TableNumber { get; set; }   // null for orders placed before tables existed

    // Foreign key + navigation to the customer
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    // One order has many items
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

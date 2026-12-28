namespace RestaurantManagement.Api.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }

    public int Quantity { get; set; }

    // Price at the time of ordering (a snapshot, not a live link to MenuItem.Price)
    public decimal UnitPrice { get; set; }
}

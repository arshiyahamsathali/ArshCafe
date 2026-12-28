namespace RestaurantManagement.Api.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }

    // One customer has many orders
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

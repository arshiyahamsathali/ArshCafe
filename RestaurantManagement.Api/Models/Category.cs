namespace RestaurantManagement.Api.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    // Navigation: one category has many menu items
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}

using RestaurantManagement.Web.Models;

namespace RestaurantManagement.Web.Services;

// Keeps menu items in memory (they reset when the app restarts)
public class MenuStore
{
    private readonly List<MenuItemViewModel> _items =
    [
        new() { Id = 1, Name = "Paneer Tikka", Category = "Starters", Price = 220 },
        new() { Id = 2, Name = "Butter Chicken", Category = "Main Course", Price = 340 },
        new() { Id = 3, Name = "Gulab Jamun", Category = "Desserts", Price = 90, IsAvailable = false }
    ];

    public IReadOnlyList<MenuItemViewModel> GetAll() => _items;

    public void Add(MenuItemViewModel item)
    {
        item.Id = _items.Max(i => i.Id) + 1;
        _items.Add(item);
    }
}
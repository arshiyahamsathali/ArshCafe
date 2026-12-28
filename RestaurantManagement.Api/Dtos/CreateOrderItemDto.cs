using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Api.Dtos;

public class CreateOrderItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "MenuItemId must be a valid menu item id.")]
    public int MenuItemId { get; set; }

    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Quantity { get; set; }
}

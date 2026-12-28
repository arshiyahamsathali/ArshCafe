using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Api.Dtos;

public class CreateOrderDto
{
    [Range(1, int.MaxValue, ErrorMessage = "CustomerId must be a valid customer id.")]
    public int CustomerId { get; set; }

    [Range(1, 12, ErrorMessage = "Table number must be 1 to 12.")]
    public int? TableNumber { get; set; }

    [MinLength(1, ErrorMessage = "An order must contain at least one item.")]
    [MaxLength(20, ErrorMessage = "An order cannot contain more than 20 different items.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

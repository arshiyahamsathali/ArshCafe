using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Api.Dtos;

// What a logged-in customer sends. There is deliberately NO CustomerId:
// the server takes it from the customer's own JWT, so nobody can order "as" someone else.
public class PlaceMyOrderDto
{
    [Required(ErrorMessage = "Choose your table.")]
    [Range(1, 12, ErrorMessage = "Table number must be 1 to 12.")]
    public int? TableNumber { get; set; }

    [MinLength(1, ErrorMessage = "An order must contain at least one item.")]
    [MaxLength(20, ErrorMessage = "An order cannot contain more than 20 different items.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

namespace RestaurantManagement.Api.Dtos;

public class OrderDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public int? TableNumber { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public List<OrderItemDto> Items { get; set; } = new();
}

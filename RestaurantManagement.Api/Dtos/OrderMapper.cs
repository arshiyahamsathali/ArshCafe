using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Dtos;

// One place that turns an Order entity into the OrderDto sent to clients
// (shared by OrdersController for staff and MyOrdersController for customers).
public static class OrderMapper
{
    public static OrderDto ToDto(Order o) => new()
    {
        Id = o.Id,
        OrderNumber = o.OrderNumber,
        OrderDate = o.OrderDate,
        Status = o.Status.ToString(),
        TotalAmount = o.TotalAmount,
        TableNumber = o.TableNumber,
        CustomerId = o.CustomerId,
        CustomerName = o.Customer?.Name ?? "",
        Items = o.Items.Select(i => new OrderItemDto
        {
            MenuItemId = i.MenuItemId,
            MenuItemName = i.MenuItem?.Name ?? "",
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.UnitPrice * i.Quantity
        }).ToList()
    };
}

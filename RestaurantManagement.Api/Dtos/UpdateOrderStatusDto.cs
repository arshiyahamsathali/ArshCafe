using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Dtos;

public class UpdateOrderStatusDto
{
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Status is not a valid order status.")]
    public OrderStatus Status { get; set; }
}

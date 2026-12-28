using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Services;

public interface IOrderService
{
    Task<List<Order>> GetAllAsync(int? customerId, OrderStatus? status, int? staffId = null);
    Task<bool> IsStaffTableAsync(int? tableNumber, int staffId);
    Task<Order?> GetByIdAsync(int id);
    Task<ServiceResult<Order>> PlaceOrderAsync(CreateOrderDto dto);
    Task<ServiceResult<Order>> UpdateStatusAsync(int id, OrderStatus newStatus);
}

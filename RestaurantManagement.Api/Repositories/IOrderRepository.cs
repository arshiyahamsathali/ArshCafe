using Microsoft.EntityFrameworkCore.Storage;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync(int? customerId, OrderStatus? status, int? staffId = null);
    Task<bool> IsStaffTableAsync(int? tableNumber, int staffId);
    Task<Order?> GetByIdAsync(int id);
    Task<List<MenuItem>> GetMenuItemsByIdsAsync(IEnumerable<int> ids);
    void Add(Order order);
    Task SaveChangesAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RestaurantManagement.Api.Data;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly RestaurantDbContext _db;

    public OrderRepository(RestaurantDbContext db)
    {
        _db = db;
    }

    // Order + Customer + Items + each item's MenuItem
    private IQueryable<Order> OrdersWithDetails()
        => _db.Orders
              .Include(o => o.Customer)
              .Include(o => o.Items).ThenInclude(i => i.MenuItem);

    public async Task<List<Order>> GetAllAsync(int? customerId, OrderStatus? status, int? staffId = null)
    {
        IQueryable<Order> query = OrdersWithDetails().AsNoTracking();   // read-only

        if (customerId.HasValue)
            query = query.Where(o => o.CustomerId == customerId.Value);

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        if (staffId.HasValue)
            query = query.Where(o => _db.CafeTables.Any(t => t.Id == o.TableNumber && t.StaffId == staffId.Value));

        return await query
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .ToListAsync();
    }

    public Task<bool> IsStaffTableAsync(int? tableNumber, int staffId)
        => _db.CafeTables.AnyAsync(t => t.Id == tableNumber && t.StaffId == staffId);

    public async Task<Order?> GetByIdAsync(int id)
        => await OrdersWithDetails().FirstOrDefaultAsync(o => o.Id == id);   // tracked, so updates can be saved

    public async Task<List<MenuItem>> GetMenuItemsByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();
        return await _db.MenuItems.Where(m => idList.Contains(m.Id)).ToListAsync();   // becomes WHERE Id IN (...)
    }

    public void Add(Order order)
        => _db.Orders.Add(order);          // marks as Added, no SQL yet

    public async Task SaveChangesAsync()
        => await _db.SaveChangesAsync();

    public async Task<IDbContextTransaction> BeginTransactionAsync()
        => await _db.Database.BeginTransactionAsync();
}

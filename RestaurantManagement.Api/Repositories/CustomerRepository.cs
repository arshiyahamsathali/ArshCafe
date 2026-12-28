using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Api.Data;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly RestaurantDbContext _db;

    public CustomerRepository(RestaurantDbContext db)
    {
        _db = db;
    }

    public async Task<List<Customer>> GetAllAsync(string? search)
    {
        IQueryable<Customer> query = _db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search) || c.Phone.Contains(search));

        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
        => await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);   // tracked, so updates can be saved

    public async Task<bool> PhoneExistsAsync(string phone, int? excludeId = null)
        => await _db.Customers.AnyAsync(c => c.Phone == phone && (excludeId == null || c.Id != excludeId));

    public async Task CopyToLoginAsync(Customer customer)
    {
        var logins = await _db.Users.Where(u => u.CustomerId == customer.Id).ToListAsync();

        foreach (var user in logins)
        {
            user.FullName = customer.Name;
            user.Phone = customer.Phone;
            user.Email = customer.Email;
        }
    }

    public async Task<bool> HasOrdersAsync(int id)
        => await _db.Orders.AnyAsync(o => o.CustomerId == id);

    public async Task AddAsync(Customer customer)
    {
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
    }

    public async Task RemoveAsync(Customer customer)
    {
        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
        => await _db.SaveChangesAsync();
}

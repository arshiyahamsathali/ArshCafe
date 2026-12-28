using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Repositories;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync(string? search);
    Task<Customer?> GetByIdAsync(int id);
    Task<bool> PhoneExistsAsync(string phone, int? excludeId = null);
    Task<bool> HasOrdersAsync(int id);
    Task AddAsync(Customer customer);
    Task RemoveAsync(Customer customer);
    Task SaveChangesAsync();
    Task CopyToLoginAsync(Customer customer);   // keeps Users in step (saved by SaveChangesAsync)
}

using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Services;

public interface IMenuItemService
{
    Task<List<MenuItem>> GetAllAsync(int? categoryId, bool? isAvailable);
    Task<(List<MenuItem> Items, int TotalCount)> GetPagedAsync(
        int? categoryId, bool? isAvailable, string? search, int page, int pageSize);
    Task<MenuItem?> GetByIdAsync(int id);
    Task<MenuItem> AddAsync(MenuItem item);
    Task SaveChangesAsync();
    Task<bool> RemoveAsync(int id);
    void SetOriginalRowVersion(MenuItem item, byte[] rowVersion);
}

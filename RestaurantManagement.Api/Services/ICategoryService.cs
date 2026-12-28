using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
}

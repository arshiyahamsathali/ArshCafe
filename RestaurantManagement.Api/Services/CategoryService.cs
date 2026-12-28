using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Api.Data;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly RestaurantDbContext _db;

    public CategoryService(RestaurantDbContext db)
    {
        _db = db;
    }

    public async Task<List<Category>> GetAllAsync()
        => await _db.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public async Task<Category?> GetByIdAsync(int id)
        => await _db.Categories.FindAsync(id);
}

using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Api.Data;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Services;

public class EfMenuItemService : IMenuItemService
{
    private readonly RestaurantDbContext _db;

    public EfMenuItemService(RestaurantDbContext db)
    {
        _db = db;
    }

    public async Task<List<MenuItem>> GetAllAsync(int? categoryId, bool? isAvailable)
    {
        IQueryable<MenuItem> query = _db.MenuItems.Include(m => m.Category);   // JOIN to Categories

        if (categoryId.HasValue)
            query = query.Where(m => m.CategoryId == categoryId.Value);

        if (isAvailable.HasValue)
            query = query.Where(m => m.IsAvailable == isAvailable.Value);

        return await query
            .OrderBy(m => m.Id)
            .AsNoTracking()          // read-only list: skip change tracking
            .ToListAsync();          // the SQL runs here (deferred execution)
    }

    public async Task<(List<MenuItem> Items, int TotalCount)> GetPagedAsync(
        int? categoryId, bool? isAvailable, string? search, int page, int pageSize)
    {
        IQueryable<MenuItem> query = _db.MenuItems.Include(m => m.Category);

        if (categoryId.HasValue)
            query = query.Where(m => m.CategoryId == categoryId.Value);

        if (isAvailable.HasValue)
            query = query.Where(m => m.IsAvailable == isAvailable.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(m => m.Name.Contains(search));

        var total = await query.CountAsync();          // how many match in all

        var items = await query
            .OrderBy(m => m.Id)
            .Skip((page - 1) * pageSize)               // skip the earlier pages
            .Take(pageSize)                            // take only this page
            .AsNoTracking()
            .ToListAsync();

        return (items, total);
    }

    public async Task<MenuItem?> GetByIdAsync(int id)
    {
        // Tracked (no AsNoTracking) so later changes can be saved
        return await _db.MenuItems
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<MenuItem> AddAsync(MenuItem item)
    {
        _db.MenuItems.Add(item);
        await _db.SaveChangesAsync();     // INSERT happens here
        return item;
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();     // UPDATE for whatever was changed on tracked entities
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var item = await _db.MenuItems.FindAsync(id);
        if (item is null) return false;

        _db.MenuItems.Remove(item);
        await _db.SaveChangesAsync();     // DELETE happens here
        return true;
    }
    public void SetOriginalRowVersion(MenuItem item, byte[] rowVersion)
    {
        _db.Entry(item).Property(m => m.RowVersion).OriginalValue = rowVersion;
    }
}

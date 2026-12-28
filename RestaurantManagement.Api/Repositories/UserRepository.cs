using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Api.Data;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly RestaurantDbContext _db;

    public UserRepository(RestaurantDbContext db) => _db = db;

    public Task<AppUser?> GetByUsernameAsync(string username)
        => _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username);

    public Task<bool> UsernameExistsAsync(string username)
        => _db.Users.AnyAsync(u => u.Username == username);

    // If the user has a new Customer attached, EF inserts the customer and the user
    // in ONE SaveChanges call, which is one transaction: both succeed or neither does.
    public async Task AddAsync(AppUser user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
    }

    // pending staff come first, so the admin sees them
    public Task<List<AppUser>> GetStaffAsync()
        => _db.Users.AsNoTracking()
                    .Where(u => u.Role == UserRoles.Staff)
                    .OrderByDescending(u => u.IsPending).ThenBy(u => u.Username)
                    .ToListAsync();

    public Task<AppUser?> GetByIdAsync(int id)
        => _db.Users.FirstOrDefaultAsync(u => u.Id == id);   // tracked, so updates can be saved

    public async Task RemoveAsync(AppUser user)
    {
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
    }

    public async Task AddRefreshTokenAsync(RefreshToken token)
    {
        _db.RefreshTokens.Add(token);
        await _db.SaveChangesAsync();
    }

    // Include(User) so we also get the user the token belongs to
    public Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash)
        => _db.RefreshTokens.Include(r => r.User)
                            .FirstOrDefaultAsync(r => r.TokenHash == tokenHash);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Repositories;

public interface IUserRepository
{
    Task<AppUser?> GetByUsernameAsync(string username);
    Task<bool> UsernameExistsAsync(string username);
    Task AddAsync(AppUser user);

    // staff management (admin)
    Task<List<AppUser>> GetStaffAsync();
    Task<AppUser?> GetByIdAsync(int id);
    Task RemoveAsync(AppUser user);

    // refresh tokens
    Task AddRefreshTokenAsync(RefreshToken token); //saves a new refresh token in the database
    Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash);//finds a token by its hash, when the app sends it back
    Task SaveChangesAsync();
}
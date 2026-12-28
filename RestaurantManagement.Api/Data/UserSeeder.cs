using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Data;

public static class UserSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<RestaurantDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher<AppUser>>();

        // The cafe owner's admin login. Its email and password come from user-secrets, never from the code.
        var config = services.GetRequiredService<IConfiguration>();
        var email = config["Admin:Email"];
        var password = config["Admin:Password"];

        var hasUsers = await db.Users.AnyAsync();

        if (!string.IsNullOrWhiteSpace(email) && password?.Length >= 8
            && !await db.Users.AnyAsync(u => u.Username == email))
        {
            var owner = new AppUser { Username = email, Email = email, Role = UserRoles.Admin };
            owner.PasswordHash = hasher.HashPassword(owner, password);
            db.Users.Add(owner);
            await db.SaveChangesAsync();
        }

        if (hasUsers) return;   // demo users already seeded

        var admin = new AppUser { Username = "admin", Role = UserRoles.Admin };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

        var staff = new AppUser { Username = "staff", Role = UserRoles.Staff };
        staff.PasswordHash = hasher.HashPassword(staff, "Staff@123");

        db.Users.AddRange(admin, staff);
        await db.SaveChangesAsync();
    }
}
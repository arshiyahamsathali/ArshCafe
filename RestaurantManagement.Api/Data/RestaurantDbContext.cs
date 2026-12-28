using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Api.Models;

namespace RestaurantManagement.Api.Data;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<AppUser> Users => Set<AppUser>();                // Phase 7
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<CafeTable> CafeTables => Set<CafeTable>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.Property(m => m.Name).IsRequired().HasMaxLength(150);
            entity.Property(m => m.Description).HasMaxLength(500);
            entity.Property(m => m.Price).HasPrecision(10, 2);
            entity.Property(m => m.RowVersion).IsRowVersion();   // Phase 8

            entity.HasOne(m => m.Category)
                  .WithMany(c => c.MenuItems)
                  .HasForeignKey(m => m.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Phone).IsRequired().HasMaxLength(20);
            entity.Property(c => c.Email).HasMaxLength(150);
            entity.HasIndex(c => c.Phone).IsUnique();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(o => o.OrderNumber).HasMaxLength(20);
            entity.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);   // store "Pending", not 0
            entity.Property(o => o.TotalAmount).HasPrecision(12, 2);

            entity.HasOne(o => o.Customer)
                  .WithMany(c => c.Orders)
                  .HasForeignKey(o => o.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);        // cannot delete a customer who has orders
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(i => i.UnitPrice).HasPrecision(10, 2);

            entity.HasOne(i => i.Order)
                  .WithMany(o => o.Items)
                  .HasForeignKey(i => i.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);         // deleting an order deletes its items

            entity.HasOne(i => i.MenuItem)
                  .WithMany()
                  .HasForeignKey(i => i.MenuItemId)
                  .OnDelete(DeleteBehavior.Restrict);        // cannot delete a menu item used in an order
        });

        // ===== Phase 7: users =====
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.FullName).HasMaxLength(100);
            entity.Property(u => u.Phone).HasMaxLength(20);
            entity.Property(u => u.Email).HasMaxLength(150);
        });

        // ===== Refresh tokens =====
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.Property(r => r.TokenHash).IsRequired().HasMaxLength(100);
            entity.HasIndex(r => r.TokenHash).IsUnique();

            entity.HasOne(r => r.User)
                  .WithMany()
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Cascade);   // deleting a user deletes their tokens
        });

        // ===== Cafe tables: 12 tables, given to staff in groups of 3 =====
        modelBuilder.Entity<CafeTable>(entity =>
        {
            entity.Property(t => t.Id).ValueGeneratedNever();   // we choose the table numbers

            entity.HasOne(t => t.Staff)
                  .WithMany()
                  .HasForeignKey(t => t.StaffId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
        modelBuilder.Entity<CafeTable>().HasData(
            Enumerable.Range(1, 12).Select(n => new CafeTable { Id = n }));

        // ===== Seed data =====
        modelBuilder.Entity<Category>().HasData(
        new Category { Id = 1, Name = "Starters" },
        new Category { Id = 2, Name = "Main Course" },
        new Category { Id = 3, Name = "Desserts" },
        new Category { Id = 4, Name = "Fast Food" },
        new Category { Id = 5, Name = "Beverages" });

        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem { Id = 1, Name = "Paneer Tikka", Description = "Grilled cottage cheese", Price = 220, IsAvailable = true, CategoryId = 1 },
            new MenuItem { Id = 2, Name = "Butter Chicken", Description = "Creamy tomato gravy", Price = 340, IsAvailable = true, CategoryId = 2 },
            new MenuItem { Id = 3, Name = "Gulab Jamun", Description = "Sweet milk dumplings", Price = 90, IsAvailable = false, CategoryId = 3 });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Asha Rao", Phone = "9876500001", Email = "asha@example.com" },
            new Customer { Id = 2, Name = "Ravi Kumar", Phone = "9876500002" });
    }
}
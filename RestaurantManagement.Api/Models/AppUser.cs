namespace RestaurantManagement.Api.Models;

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";   // never the plain password
    public string Role { get; set; } = UserRoles.Staff;

    // Only for role Customer: the customer record this login belongs to.
    // Admin and Staff users have no customer record, so these are optional.
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    // Filled at sign-up. For customers they are a copy of the Customer record.
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    // true = a new staff account waiting for the admin. It cannot sign in yet.
    public bool IsPending { get; set; }
}

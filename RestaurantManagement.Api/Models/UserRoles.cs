namespace RestaurantManagement.Api.Models;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Customer = "Customer";   // people who sign up themselves

    // for [Authorize(Roles = ...)]: staff-side endpoints that customers must not reach
    public const string AdminOrStaff = Admin + "," + Staff;
}

namespace RestaurantManagement.Api.Models;

public class CafeTable
{
    public int Id { get; set; }          // the table number

    // the staff member who serves this table (null = nobody yet)
    public int? StaffId { get; set; }
    public AppUser? Staff { get; set; }
}

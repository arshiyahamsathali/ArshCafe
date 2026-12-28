namespace RestaurantManagement.Api.Dtos;

public class TableGroupDto
{
    public int FirstTable { get; set; }
    public int LastTable { get; set; }
    public int? StaffId { get; set; }
}

public class AssignTablesDto
{
    public int? StaffId { get; set; }   // null = remove the staff from these tables
}

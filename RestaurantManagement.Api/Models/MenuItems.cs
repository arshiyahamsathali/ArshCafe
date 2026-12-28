namespace RestaurantManagement.Api.Models;

public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;

    // Foreign key + navigation to the parent
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    // Phase 8: version stamp, filled in by SQL Server
    public byte[] RowVersion { get; set; } = [];
}
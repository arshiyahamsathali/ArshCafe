using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Api.Dtos;

public class UpdateMenuItemDto
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
    public string Name { get; set; } = "";

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Price must be between 0.01 and 100000.")]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be a valid category id.")]
    public int CategoryId { get; set; }
    [Required(ErrorMessage = "RowVersion is required.")]
    public byte[]? RowVersion { get; set; }

}

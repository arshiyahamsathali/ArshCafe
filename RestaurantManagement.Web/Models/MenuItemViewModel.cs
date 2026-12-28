using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Web.Models;

public class MenuItemViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(150)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Please choose a category.")]
    public string Category { get; set; } = "";

    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100000.")]
    [Display(Name = "Price (INR)")]
    public decimal Price { get; set; }

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; } = true;
}
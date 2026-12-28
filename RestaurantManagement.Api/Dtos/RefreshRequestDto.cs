using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Api.Dtos;

public class RefreshRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = "";
}
using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Api.Dtos;

public class LoginDto
{
    [Required] public string Username { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
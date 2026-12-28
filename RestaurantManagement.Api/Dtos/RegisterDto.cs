using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Api.Dtos;

// Note: the user may choose only Customer or Staff, so nobody can sign up as Admin.
// A Staff account stays pending until the admin approves it.
public class RegisterDto
{
    // optional: when it is left empty, the phone number is used to log in.
    // At least one letter or underscore, so a username can never look like someone's phone number.
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Username must be 3 to 30 characters.")]
    [RegularExpression(@"^(?=.*[A-Za-z_])[A-Za-z0-9_]+$", ErrorMessage = "Username can use letters, digits and underscores, with at least one letter.")]
    public string? Username
    {
        get => _username;
        set => _username = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
    private string? _username;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone must be exactly 10 digits.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email is not a valid email address.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    public string? Email
    {
        get => _email;
        set => _email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
    private string? _email;

    [RegularExpression("^(Customer|Staff)$", ErrorMessage = "Choose Customer or Staff.")]
    public string AccountType { get; set; } = "Customer";
}

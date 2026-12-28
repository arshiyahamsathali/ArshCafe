namespace RestaurantManagement.Api.Dtos;

public class LoginResponseDto
{
    public string Token { get; set; } = "";
    public string RefreshToken { get; set; } = "";
    public string Role { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public bool Pending { get; set; }   // staff waiting for approval: no tokens are given
}
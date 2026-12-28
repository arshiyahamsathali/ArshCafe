namespace RestaurantManagement.Api.Models;

public class RefreshToken
{
    public int Id { get; set; }
    public string TokenHash { get; set; } = "";   // we store a hash, never the real token
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAt { get; set; }      // set when the token is cancelled

    public int UserId { get; set; }
    public AppUser? User { get; set; }
}
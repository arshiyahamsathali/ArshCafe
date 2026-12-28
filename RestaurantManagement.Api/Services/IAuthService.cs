using RestaurantManagement.Api.Dtos;

namespace RestaurantManagement.Api.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto dto);
    Task<ServiceResult<LoginResponseDto>> RegisterAsync(RegisterDto dto);
    Task<LoginResponseDto?> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}
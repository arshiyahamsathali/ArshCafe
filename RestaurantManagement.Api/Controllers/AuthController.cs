using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Services;

namespace RestaurantManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);
        if (result is null) return Unauthorized("Invalid username or password.");
        return Ok(result);
    }

    // POST /api/auth/register  (Customer: signed in at once. Staff: waits for approval)
    [HttpPost("register")]
    public async Task<ActionResult<LoginResponseDto>> Register(RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);

        if (!result.Succeeded)
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Registration failed",
                detail: result.Message);

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    // POST /api/auth/refresh  (swap a refresh token for a new access token + refresh token)
    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponseDto>> Refresh(RefreshRequestDto dto)
    {
        var result = await _auth.RefreshAsync(dto.RefreshToken);
        if (result is null) return Unauthorized("Invalid or expired refresh token.");
        return Ok(result);
    }

    // POST /api/auth/logout  (cancel the refresh token on the server)
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequestDto dto)
    {
        await _auth.LogoutAsync(dto.RefreshToken);
        return NoContent();
    }
}
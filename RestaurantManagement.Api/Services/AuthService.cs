using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using RestaurantManagement.Api.Dtos;
using RestaurantManagement.Api.Models;
using RestaurantManagement.Api.Options;
using RestaurantManagement.Api.Repositories;

namespace RestaurantManagement.Api.Services;

public class AuthService : IAuthService
{
    private const int RefreshTokenDays = 7;

    private readonly IUserRepository _users;
    private readonly ICustomerRepository _customers;
    private readonly IPasswordHasher<AppUser> _hasher;
    private readonly JwtOptions _jwt;

    public AuthService(
        IUserRepository users,
        ICustomerRepository customers,
        IPasswordHasher<AppUser> hasher,
        IOptions<JwtOptions> jwt)
    {
        _users = users;
        _customers = customers;
        _hasher = hasher;
        _jwt = jwt.Value;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByUsernameAsync(dto.Username);
        if (user is null) return null;

        var check = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (check == PasswordVerificationResult.Failed) return null;

        if (user.IsPending) return PendingResponse(user);

        return await CreateTokensAsync(user);
    }

    public async Task<ServiceResult<LoginResponseDto>> RegisterAsync(RegisterDto dto)
    {
        var phone = dto.Phone.Trim();
        var username = dto.Username ?? phone;   // no username: log in with the phone number

        if (await _users.UsernameExistsAsync(username))
            return ServiceResult<LoginResponseDto>.Fail(ServiceError.Conflict, dto.Username is null
                ? "An account with this phone number already exists."
                : "That username is already taken.");

        var isStaff = dto.AccountType == UserRoles.Staff;

        if (!isStaff && await _customers.PhoneExistsAsync(phone))
            return ServiceResult<LoginResponseDto>.Fail(ServiceError.Conflict, "A customer with this phone number already exists.");

        var email = dto.Email;

        var user = isStaff
            ? new AppUser
            {
                Username = username,
                Role = UserRoles.Staff,
                Phone = phone,
                Email = email,
                IsPending = true                              // the admin must approve first
            }
            : new AppUser
            {
                Username = username,
                Role = UserRoles.Customer,
                FullName = username,
                Phone = phone,
                Email = email,
                Customer = new Customer { Name = username, Phone = phone, Email = email }
            };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        await _users.AddAsync(user);

        if (user.IsPending)
            return ServiceResult<LoginResponseDto>.Ok(PendingResponse(user));

        // sign the new user in straight away
        return ServiceResult<LoginResponseDto>.Ok(await CreateTokensAsync(user));
    }

    // Swap a valid refresh token for a new access token + a new refresh token
    public async Task<LoginResponseDto?> RefreshAsync(string refreshToken)
    {
        var stored = await _users.GetRefreshTokenAsync(Hash(refreshToken));

        if (stored is null || stored.User is null
            || stored.RevokedAt is not null            // already used or cancelled
            || stored.ExpiresAt <= DateTime.UtcNow)    // too old
            return null;

        stored.RevokedAt = DateTime.UtcNow;            // the old one is now used up
        return await CreateTokensAsync(stored.User);   // saves the old change and the new token together
    }

    // Cancel a refresh token on the server
    public async Task LogoutAsync(string refreshToken)
    {
        var stored = await _users.GetRefreshTokenAsync(Hash(refreshToken));
        if (stored is null || stored.RevokedAt is not null) return;

        stored.RevokedAt = DateTime.UtcNow;
        await _users.SaveChangesAsync();
    }

    private static LoginResponseDto PendingResponse(AppUser user)
        => new() { Role = user.Role, Pending = true };

    private async Task<LoginResponseDto> CreateTokensAsync(AppUser user)
    {
        var response = CreateAccessToken(user);

        // a long random text; the user gets it, the database keeps only its hash
        var rawRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        await _users.AddRefreshTokenAsync(new RefreshToken
        {
            TokenHash = Hash(rawRefreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(RefreshTokenDays),
            UserId = user.Id
        });

        response.RefreshToken = rawRefreshToken;
        return response;
    }

    private LoginResponseDto CreateAccessToken(AppUser user)
    {
        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role)
        };

        // lets later endpoints know which customer is calling, without trusting the client
        if (user.CustomerId.HasValue)
            claims.Add(new Claim("customerId", user.CustomerId.Value.ToString()));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expires,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new LoginResponseDto
        {
            Token = new JsonWebTokenHandler().CreateToken(descriptor),
            Role = user.Role,
            ExpiresAt = expires
        };
    }

    // One-way scramble: we can compare hashes, but nobody can turn a hash back into the token
    private static string Hash(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
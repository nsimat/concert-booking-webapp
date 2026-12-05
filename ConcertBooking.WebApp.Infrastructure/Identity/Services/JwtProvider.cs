using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace ConcertBooking.WebApp.Infrastructure.Identity.Services;

internal sealed class JwtProvider(
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration,
    TimeProvider clock) : IJwtProvider
{
    public async Task<Result<string>> GenerateAccessTokenAsync(
        Guid userId,
        string email,
        IEnumerable<string> roles)
    {
        ApplicationUser? user = await userManager.FindByIdAsync(userId.ToString());

        if(user == null)
        {
            return new Error(
                "Auth.UserNotFound",
                $"User with ID '{userId}' not found.",
                ErrorType.NotFound);
        }

        DateTime expiresAt = clock.GetUtcNow()
            .UtcDateTime
            .AddMinutes(Convert.ToDouble(configuration["Jwt:ExpiryInMinutes"] ?? "15", CultureInfo.InvariantCulture));

        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(ClaimTypes.Email, user.Email == email ? email : string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.CreateVersion7().ToString()),
            // Inject roles as claims into the token, allowing application to authorize users based on their roles.
            .. roles.Select(role => new Claim(ClaimTypes.Role, role))
        ];

        var secret = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT secret key is not configured.")));

        var credentials = new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"],
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            SigningCredentials = credentials
        };

        var tokenHandler = new JsonWebTokenHandler();
        var jwt = tokenHandler.CreateToken(tokenDescriptor);

        return jwt;
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public string Hash(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));

    public async Task<Result<ClaimsPrincipal>> GetPrincipalFromExpiredTokenAsync(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidAudience = configuration["Jwt:Audience"],
            ValidateIssuer = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"]!)),
            ValidateLifetime = false // ⚠️ Important: Get claims from an expired token to refresh it.
        };

        var tokenHandler = new JsonWebTokenHandler();

        TokenValidationResult result = await tokenHandler.ValidateTokenAsync(token, tokenValidationParameters);

        if (!result.IsValid ||
            result.SecurityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            return new Error(
                "Auth.InvalidToken",
                "Invalid token.",
                ErrorType.Unauthorized);
        }

        return new ClaimsPrincipal(result.ClaimsIdentity);
    }

    // Revoke the refresh token for the user associated with the provided access token
    public async Task<Result> Revoke(string refreshToken) // string accessToken
    {
        // Find the user associated with this token (even if the Access Token is already expired)
        ApplicationUser? user = userManager.Users.FirstOrDefault(u => u.RefreshToken == refreshToken);
        if(user is null)
        {
            return new Error(
                "Auth.UserNotFound",
                "User not Found when revoking token",
                ErrorType.NotFound);
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = clock.GetUtcNow();
        await userManager.UpdateAsync(user);

        // Return a successful result indicating that the refresh token has been revoked.
        return Result.Success();

        //var principalResult = await GetPrincipalFromExpiredTokenAsync(accessToken);
        /*var userId = principalResult.Data.FindFirstValue(ClaimTypes.NameIdentifier);
        if(userId is null)
            return new Error("Auth.UserIdNotFound", "User ID not found when revoking token.", ErrorType.Unauthorized);

        var user = await userManager.FindByIdAsync(userId);
        if(user is null)
            return new Error("Auth.UserNotFound", "User not Found when revoking token", ErrorType.NotFound);

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await userManager.UpdateAsync(user);

        // Return a successful result indicating that the refresh token has been revoked.
        return Result.Success();*/
    }
}

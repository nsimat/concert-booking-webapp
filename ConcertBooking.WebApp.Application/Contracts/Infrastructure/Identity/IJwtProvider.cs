using System.Security.Claims;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;

namespace ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;

/// <summary>
/// Provides functionality for generating and refreshing authentication tokens.
/// </summary>
public interface IJwtProvider
{
    Task<Result<string>> GenerateAccessTokenAsync(Guid userId,string email, IEnumerable<string> roles);
    string GenerateRefreshToken();
    string Hash(string refreshToken);// à supprimer si on ne stocke pas le refresh token dans la base de données
    Task<Result<ClaimsPrincipal>> GetPrincipalFromExpiredTokenAsync(string token);
    Task<Result> Revoke(string refreshToken);
}
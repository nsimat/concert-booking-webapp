using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;

public interface IIdentityService
{
    Task<Result<bool>> CheckUserByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Result<Guid>> RegisterAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<Result<AccessTokenResponse>> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<Result<AccessTokenResponse>> RefreshAsync(string accessToken, CancellationToken cancellationToken = default);
    Task<Result> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result> LogoutAsync();
    Task<Result> AddRoleToUserAsync(string email, string role, CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents the response returned after generating or refreshing an authentication token.
/// </summary>
/// <param name="AccessToken">The access token used for authenticating subsequent requests.</param>
/// <param name="RefreshToken">The refresh token used to obtain a new access token when the current one expires.</param>
/// <param name="ExpiresAt">The expiration date and time of the access token.</param>
public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt);
public sealed record AccessTokenResponse(string AccessToken);

using System.Globalization;
using System.Security.Claims;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Infrastructure.Identity.Data;
using ConcertBooking.WebApp.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;


namespace ConcertBooking.WebApp.Infrastructure.Identity.services;

internal sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    AppIdentityDbContext identityDbContext,
    IJwtProvider tokenService,
    IConfiguration configuration,
    TimeProvider clock,
    IHttpContextAccessor httpContextAccessor) : IIdentityService
{
    private const string _refreshTokenCookieName = "refreshToken";

    private static readonly Error _invalidCredentials = new Error(
        "Auth.InvalidCredentials",
        "Email or password is invalid.",
        ErrorType.Unauthorized);

    //1
    public async Task<Result<bool>> CheckUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);
        return user != null;
    }

    //2
    public async Task<Result<Guid>> RegisterAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        const string defaultRole = "Customer";

        if(!await roleManager.RoleExistsAsync(defaultRole))
        {
            return Error.InternalServerError("Auth.RoleNotFound", $"The default role '{defaultRole}' does not exist.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email
        };

        // We choose to use a transaction grouping the user creation and the role addition
        await using IDbContextTransaction transaction = await identityDbContext.Database.BeginTransactionAsync(cancellationToken);

        // Create the user
        IdentityResult createResult = await userManager.CreateAsync(user, password);

        if(!createResult.Succeeded)
        {
            return ToError("Auth.RegisterFailed", createResult, ErrorType.Validation);
        }

        // Create the user role
        IdentityResult roleResult = await userManager.AddToRoleAsync(user, defaultRole);
        if(!roleResult.Succeeded)
        {
            return ToError("Auth.RoleAssignmentFailed", roleResult, ErrorType.InternalServerError);
        }
        // No commit. Then automatic rollback with call to Dispose()

        // Transaction committed
        await transaction.CommitAsync(cancellationToken);
        return user.Id;
    }

    //3
    public async Task<Result<AccessTokenResponse>> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);
        if(user is null || !await userManager.CheckPasswordAsync(user, password))
        {
            return _invalidCredentials;
        }

        return await IssueTokensAsync(user);
    }

    private async Task<Result<AccessTokenResponse>> IssueTokensAsync(ApplicationUser user)
    {
        IList<string> roles = await userManager.GetRolesAsync(user);
        Result<string> accessToken = await tokenService.GenerateAccessTokenAsync(user.Id, user.Email!, roles);
        var refreshToken = tokenService.GenerateRefreshToken();
        var expiryDays = double.Parse(configuration["Jwt:RefreshTokenExpiryDays"]!, CultureInfo.InvariantCulture);

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = clock.GetUtcNow().AddDays(expiryDays);

        await userManager.UpdateAsync(user);

        // Place the refresh token in a secure, HttpOnly cookie
        SetRefreshTokenCookie(refreshToken, user.RefreshTokenExpiryTime.Value);

        // Return the access token to the client
        return new AccessTokenResponse(accessToken.Data);
    }

    //4
    public async Task<Result<AccessTokenResponse>> RefreshAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        // Automatic reading of the refresh token from the secure, HttpOnly cookie
        var refreshToken = httpContextAccessor.HttpContext?.Request.Cookies[_refreshTokenCookieName];
        if (string.IsNullOrEmpty(refreshToken))
        {
            return new Error("Auth.MissingRefreshToken", "Missing refresh token", ErrorType.Unauthorized);
        }

        Result<ClaimsPrincipal> principal = await tokenService.GetPrincipalFromExpiredTokenAsync(accessToken);
        var userId = Guid.Parse(principal.Data.FindFirstValue(ClaimTypes.NameIdentifier) ?? "");

        if (userId == Guid.Empty)
        {
            return new Error("Auth.InvalidAccessToken", "Invalid access token", ErrorType.Unauthorized);
        }

        ApplicationUser? user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null ||
            user.RefreshToken != refreshToken ||
            user.RefreshTokenExpiryTime <= clock.GetUtcNow())
        {
            return new Error("Auth.InvalidOrExpiredRefreshToken", "Invalid or expired refresh token", ErrorType.Unauthorized);
        }

        // Rotation of the refresh token: generate a new refresh token and update the user's record in the database
        IList<string> roles = await userManager.GetRolesAsync(user);
        Result<string> newAccessToken = await tokenService.GenerateAccessTokenAsync(user.Id, user.Email!, roles);
        var newRefreshToken = tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = clock.GetUtcNow().AddDays(7);
        await userManager.UpdateAsync(user);

        SetRefreshTokenCookie(newRefreshToken, user.RefreshTokenExpiryTime.Value);

        return new AccessTokenResponse(newAccessToken.Data);
    }

    //5
    public async Task<Result> DeleteUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ApplicationUser? user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Error.NotFound("User.NotFound", "User not found");
        }

        IdentityResult deleteResult = await userManager.DeleteAsync(user);
        if (!deleteResult.Succeeded)
        {
            return ToError("User.DeleteFailed", deleteResult, ErrorType.InternalServerError);
        }

        return Result.Success();
    }

    // On logout, the server revokes the refresh token in the database and instructs the browser to clear the cookies by setting an expired timestamp.
    public async Task<Result> LogoutAsync()
    {
        // 1. Retrieve the Refresh Token directly from the incoming cookie
        var refreshToken = httpContextAccessor.HttpContext?.Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return new Error("Auth.InvalidToken", "No refresh token provided.", ErrorType.Unauthorized);
        }

        Result result = await tokenService.Revoke(refreshToken);

        if (result.IsFailure)
        {
            return Error.InternalServerError("Token.RevokeFailed", "Failed to revoke token.");
        }

        // 2. Browser-side cookie deletion (passing the exact same options)
        HttpResponse? response = httpContextAccessor.HttpContext?.Response;
        response?.Cookies.Delete(_refreshTokenCookieName);
        return Result.Success();
    }

    public async Task<Result> AddRoleToUserAsync(string email, string role, CancellationToken cancellationToken = default)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Error.NotFound("User.NotFound", "User not found");
        }

        if (!await roleManager.RoleExistsAsync(role))
        {
            return Error.NotFound("Role.NotFound", $"Role '{role}' does not exist.");
        }

        IdentityResult result = await userManager.AddToRoleAsync(user, role);
        if (!result.Succeeded)
        {
            return ToError("User.AddRoleFailed", result, ErrorType.InternalServerError);
        }

        return Result.Success();
    }

    private void SetRefreshTokenCookie(string token, DateTimeOffset expiresAt)
    {
        // Set the refresh token in a secure, HttpOnly cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true, // Prevents JavaScript access to the cookie, mitigating XSS attacks
            Secure = true,   // Ensures the cookie is sent only over HTTPS
            SameSite = SameSiteMode.Strict, // Prevents the cookie from being sent with cross-site requests, mitigating CSRF attacks
            Path = "/", // Set the path for the cookie
            Expires = expiresAt.UtcDateTime
        };
        // Assuming you have access to the HttpContext, you can set the cookie like this:
        HttpResponse? response = httpContextAccessor.HttpContext?.Response;
        response?.Cookies.Append(_refreshTokenCookieName, token, cookieOptions);
    }

    private static Error ToError(string code, IdentityResult result, ErrorType type) =>
        new(code, string.Join(", ", result.Errors.Select(e => e.Description)), type);
    // 'UserManager' uses the same scoped instance of 'AppIdentityDbContext'. 'SaveChangesAsync' stores at the same time the revocation of the old 'AccessToken' and the new 'AccessToken'.
}

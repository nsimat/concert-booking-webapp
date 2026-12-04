using Microsoft.AspNetCore.Identity;

namespace ConcertBooking.WebApp.Infrastructure.Identity.Entities;

internal sealed class ApplicationUser : IdentityUser<Guid> 
{
    public string? RefreshToken { get; set; }
    public DateTimeOffset? RefreshTokenExpiryTime { get; set; }
}
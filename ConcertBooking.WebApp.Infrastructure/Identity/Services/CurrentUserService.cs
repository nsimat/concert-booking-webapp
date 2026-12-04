using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using Microsoft.AspNetCore.Http;

namespace ConcertBooking.WebApp.Infrastructure.Identity.Services;

internal class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;
    
    public Guid? UserId => Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email);

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public bool IsInRole(string role) => Principal?.IsInRole(role) ?? false;
}
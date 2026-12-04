namespace ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;

public interface ICurrentUserService 
{
    public Guid? UserId { get; }
    public string? Email { get; }
    public bool IsAuthenticated { get; }
    bool IsInRole(string role); // Est-ce nécessaire ici ?
}
// Rôle métier: Provides access to the current user's information, enabling personalized experiences, authorization checks, and user-specific data retrieval. Retrieves the current user's ID, username, and roles from the authentication context, facilitating secure and context-aware operations within the application without depending on ASP.NET.
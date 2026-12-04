namespace ConcertBooking.WebApp.Api.Contracts.Identity;

public record RegisterUserRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? PhoneNumber);
    

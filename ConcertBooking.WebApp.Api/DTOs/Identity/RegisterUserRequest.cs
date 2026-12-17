namespace ConcertBooking.WebApp.Api.DTOs.Identity;

public record RegisterUserRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? PhoneNumber);


namespace ConcertBooking.WebApp.Api.DTOs.Identity;

public record LoginUserRequest(
    string Email,
    string Password);

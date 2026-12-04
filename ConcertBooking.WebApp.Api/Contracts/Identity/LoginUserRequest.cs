namespace ConcertBooking.WebApp.Api.Contracts.Identity;

public record LoginUserRequest(
    string Email,
    string Password);
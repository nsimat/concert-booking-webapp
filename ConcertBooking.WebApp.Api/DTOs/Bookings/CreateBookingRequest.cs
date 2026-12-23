namespace ConcertBooking.WebApp.Api.DTOs.Bookings;

public record CreateBookingRequest(Guid ConcertId, List<string> SeatNumbers);

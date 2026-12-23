namespace ConcertBooking.WebApp.Api.DTOs.Bookings;

public class BookTicketsRequest
{
    public Guid ConcertId { get; set; }
    public List<string> SelectedSeats { get; set; }
}

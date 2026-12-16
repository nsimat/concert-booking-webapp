namespace ConcertBooking.WebApp.Api.Contracts.Bookings;

public class BookTicketsRequest
{
    public Guid ConcertId { get; set; }
    public List<int> SelectedSeats { get; set; }
}

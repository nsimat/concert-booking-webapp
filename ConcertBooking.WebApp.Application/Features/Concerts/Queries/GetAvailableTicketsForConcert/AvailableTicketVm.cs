namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetAvailableTicketsForConcert;

public class AvailableTicketVm
{
    public Guid ConcertId { get; set; }
    public required string ConcertName { get; set; }
    public List<string> AvailableSeats { get; set; }
}

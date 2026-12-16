namespace ConcertBooking.WebApp.Application.Features.Tickets.Commands;

public class BookingVm
{
    public Guid BookingId { get; set; }
    public DateTimeOffset BookingDate { get; set; }
    public string ConcertName { get; set; }
    public List<TicketVm> Tickets { get; set; }
}

using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertsListBySearch;

public class ConcertListVm
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public DateTimeOffset ConcertDateTime { get; set; }
    public decimal TicketPrice { get; set; }
    public ConcertStatus Status { get; set; }
    public int AvailableSeats { get; set; }
    public required string VenueName { get; set; }
    public required string ArtistName { get; set; }
    public required string Style { get; set; }
}

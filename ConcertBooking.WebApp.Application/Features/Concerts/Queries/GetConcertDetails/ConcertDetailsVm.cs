using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertDetails;

public class ConcertDetailsVm
{
    public Guid ConcertId { get; set; }
    public required string ConcertName { get; set; }
    public DateTimeOffset ConcertDateTime { get; set; }
    public string? Description { get; set; }
    public string? ConcertImageUrl { get; set; }
    public ConcertStatus Status { get; set; }
    public string ArtistStageName { get; set; }
    public string? ArtistImage { get; set; }
    public string VenueName { get; set; }
    public string VenueAddress { get; set; }
}

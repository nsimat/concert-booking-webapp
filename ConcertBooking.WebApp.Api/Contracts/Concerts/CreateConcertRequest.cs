using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Api.Contracts.Concerts;

public class CreateConcertRequest
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public ConcertStatus Status { get; set; }
    public DateTimeOffset DateTime { get; set; }
    public Guid VenueId { get; set; }
    public Guid ArtistId { get; set; }
}

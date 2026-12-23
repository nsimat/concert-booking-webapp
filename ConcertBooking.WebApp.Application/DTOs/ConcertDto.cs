using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Application.DTOs;

public class ConcertDto
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public ConcertStatus Status { get; set; }
    public DateTimeOffset DateTime { get; set; }
    public decimal TicketPrice { get; set; }
    public int AvailableSeats { get; set; }
    public Guid VenueId { get; set; }
    public Venue Venue { get; set; }
    public Guid ArtistId { get; set; }
    public Artist Artist { get; set; }
}

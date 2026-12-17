namespace ConcertBooking.WebApp.Api.DTOs.Venues;

public class VenueRequest
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required int SeatCapacity { get; set; }
}

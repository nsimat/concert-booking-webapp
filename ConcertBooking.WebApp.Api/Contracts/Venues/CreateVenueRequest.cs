namespace ConcertBooking.WebApp.Api.Contracts.Venues;

public class CreateVenueRequest
{
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required int SeatCapacity { get; set; }
}

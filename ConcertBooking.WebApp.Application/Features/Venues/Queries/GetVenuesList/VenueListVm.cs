namespace ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenuesList;

public sealed record VenueListVm(
    Guid Id,
    string Name,
    string Address,
    int SeatCapacity);

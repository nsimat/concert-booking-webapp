using ConcertBooking.WebApp.Domain.Entities;

namespace ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenueDetails;

public sealed record VenueDetailVm(
    Guid Id,
    string Name,
    string Address,
    int SeatCapacity,
    ICollection<Concert> Concerts
);

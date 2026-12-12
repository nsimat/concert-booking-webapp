using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.UpdateVenue;

public sealed record UpdateVenueCommand(
    Guid Id,
    string Name,
    string Address,
    int SeatCapacity)
    : IRequest<Result<Unit>>;

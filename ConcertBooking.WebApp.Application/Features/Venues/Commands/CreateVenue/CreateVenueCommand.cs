using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.CreateVenue;

public sealed record CreateVenueCommand(
    string Name,
    string Address,
    int SeatCapacity)
    : IRequest<Result<Guid>>;

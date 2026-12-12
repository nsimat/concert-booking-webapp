using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.DeleteVenue;

public sealed record DeleteVenueCommand(Guid VenueId) : IRequest<Result<Unit>>;

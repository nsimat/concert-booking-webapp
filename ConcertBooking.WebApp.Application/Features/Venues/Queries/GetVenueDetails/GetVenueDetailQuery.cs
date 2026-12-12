using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenueDetails;

public sealed record GetVenueDetailQuery(Guid Id) : IRequest<Result<VenueDetailVm>>;

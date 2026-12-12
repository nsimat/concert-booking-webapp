using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenuesList;

public sealed record GetVenuesListQuery() : IRequest<Result<List<VenueListVm>>>;

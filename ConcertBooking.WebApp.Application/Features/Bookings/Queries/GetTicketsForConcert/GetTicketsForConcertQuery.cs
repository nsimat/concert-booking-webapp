using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Queries.GetTicketsForConcert;

public sealed record GetTicketsForConcertQuery(Guid ConcertId) : IRequest<Result<List<DashboardVm>>>;

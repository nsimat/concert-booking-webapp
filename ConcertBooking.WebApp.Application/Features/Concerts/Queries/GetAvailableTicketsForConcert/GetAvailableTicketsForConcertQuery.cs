using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetAvailableTicketsForConcert;

public sealed record GetAvailableTicketsForConcertQuery(Guid ConcertId) : IRequest<Result<AvailableTicketVm>>;

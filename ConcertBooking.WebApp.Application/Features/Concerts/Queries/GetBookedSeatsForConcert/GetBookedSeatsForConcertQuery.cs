using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetBookedSeatsForConcert;

public record GetBookedSeatsForConcertQuery(Guid ConcertId) : IRequest<Result<List<string>>>;

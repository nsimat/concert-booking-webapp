using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.DeleteConcert;

public sealed record DeleteConcertCommand(Guid ConcertId) : IRequest<Result<Unit>>;

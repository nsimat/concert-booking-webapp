using ConcertBooking.WebApp.Application.DTOs;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertDetails;

public sealed record GetConcertDetailsQuery(Guid ConcertId) : IRequest<Result<ConcertDto>>;

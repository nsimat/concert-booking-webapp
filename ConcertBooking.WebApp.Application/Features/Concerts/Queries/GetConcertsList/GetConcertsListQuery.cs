using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertsList;

public sealed record GetConcertsListQuery() : IRequest<Result<List<ConcertListVm>>>;

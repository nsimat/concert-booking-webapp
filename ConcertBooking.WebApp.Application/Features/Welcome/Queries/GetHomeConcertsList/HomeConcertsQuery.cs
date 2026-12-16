using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Welcome.Queries.GetHomeConcertsList;

public sealed record HomeConcertsQuery() : IRequest<Result<List<HomeConcertVm>>>;

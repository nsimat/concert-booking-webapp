using ConcertBooking.WebApp.Application.Common;
using ConcertBooking.WebApp.Application.DTOs;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertsListBySearch;

public sealed record GetConcertsListBySearchQuery(
    string SearchTerm,
    string Style,
    int PageNumber,
    int PageSize)
    : IRequest<Result<PagedResult<ConcertDto>>>;

using ConcertBooking.WebApp.Application.Common;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.DTOs;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertsListBySearch;

internal class GetConcertsListBySearchQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetConcertsListBySearchQuery, Result<PagedResult<ConcertDto>>>
{
    public async Task<Result<PagedResult<ConcertDto>>> Handle(GetConcertsListBySearchQuery request, CancellationToken cancellationToken)
    {
        // 1. Retrieve the list of concerts based on the search criteria from the database.
        // For demonstration purposes, let's assume we have a method GetConcertsBySearchCriteriaAsync that fetches the data.
        var concerts = await unitOfWork.ConcertRepository.GetConcertsBySearchCriteriaAsync(
            request.SearchTerm, request.Style, request.PageNumber, request.PageSize, cancellationToken);

        var concertDtos = concerts.Items.Select(concert => new ConcertDto
        {
            Id = concert.Id,
            Title = concert.Title,
            Description = concert.Description,
            ImageUrl = concert.ImageUrl,
            DateTime = concert.DateTime,
            TicketPrice = concert.TicketPrice,
            Status = concert.Status,
            AvailableSeats = concert.AvailableSeats,
            VenueId = concert.Venue.Id,
            Venue = concert.Venue,
            ArtistId = concert.Artist.Id,
            Artist = concert.Artist
        }).ToList();

        // 2. Convert the list of concerts to a PagedResult<ConcertDto> and return it.
        var pagedResult = new PagedResult<ConcertDto>(concertDtos, concerts.TotalCount, request.PageNumber, request.PageSize);

        // 3. Return the result.
        return pagedResult;
    }
}

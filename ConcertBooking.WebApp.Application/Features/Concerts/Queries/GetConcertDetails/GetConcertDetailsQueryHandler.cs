using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.DTOs;
using ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertDetails;

internal class GetConcertDetailsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetConcertDetailsQuery, Result<ConcertDto>>
{
    public async Task<Result<ConcertDto>> Handle(GetConcertDetailsQuery request, CancellationToken cancellationToken)
    {
        // 3. Retrieve the concert details from the database using the provided ID
        Concert? concert = await unitOfWork.
            ConcertRepository
            .GetByIdAsync(request.ConcertId, cancellationToken);

        if (concert is null)
        {
            return ConcertErrors.ConcertNotFound(request.ConcertId);
        }

        // 4. Return the concert details as a ConcertDto object wrapped in a Result
        var concertDto = new ConcertDto()
        {
            Id = concert.Id,
            Title = concert.Title,
            DateTime = concert.DateTime,
            Description = concert.Description,
            ImageUrl = concert.ImageUrl,
            Status = concert.Status,
            TicketPrice = concert.TicketPrice,
            AvailableSeats = concert.AvailableSeats,
            VenueId = concert.Venue.Id,
            Venue = concert.Venue,
            ArtistId = concert.Artist.Id,
            Artist = concert.Artist
        };
        return concertDto;
    }
}

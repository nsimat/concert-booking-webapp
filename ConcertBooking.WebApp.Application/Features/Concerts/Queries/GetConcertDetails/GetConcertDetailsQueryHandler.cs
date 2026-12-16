using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertDetails;

internal class GetConcertDetailsQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IMapper mapper)
    : IRequestHandler<GetConcertDetailsQuery, Result<ConcertDetailsVm>>
{
    public async Task<Result<ConcertDetailsVm>> Handle(GetConcertDetailsQuery request, CancellationToken cancellationToken)
    {
        // 1. Check if the current user is authenticated
        /*if (!currentUser.IsAuthenticated)
        {
            return ConcertErrors.NotAuthenticated;
        }

        // 2. Check if th current user has the necessary permissions to view concert details
        if (!currentUser.IsInRole("Admin") && !currentUser.IsInRole("Manager") && !currentUser.IsInRole("Customer"))
        {
            return ConcertErrors.NotAuthorized;
        }*/
        // 3. Retrieve the concert details from the database using the provided ID
        Concert? concert = await unitOfWork.
            ConcertRepository
            .GetByIdAsync(request.ConcertId, cancellationToken);

        if (concert is null)
        {
            return ConcertErrors.ConcertNotFound(request.ConcertId);
        }

        // 4. Return the concert details as a ConcertDetailsVm object wrapped in a Result
        var concertDetailsVm = new ConcertDetailsVm()
        {
            ConcertId = concert.Id,
            ConcertName = concert.Title,
            ConcertDateTime = concert.DateTime,
            Description = concert.Description,
            ConcertImageUrl = concert.ImageUrl,
            Status = concert.Status,
            ArtistStageName = concert.Artist.StageName,
            ArtistImage = concert.Artist.ImageUrl,
            VenueName = concert.Venue.Name,
            VenueAddress = concert.Venue.Address
        };
        return concertDetailsVm;
    }
}

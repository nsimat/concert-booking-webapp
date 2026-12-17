using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.ImageUrl;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.CreateConcert;

internal sealed class CreateConcertCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IUtilityService utilityService) : IRequestHandler<CreateConcertCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateConcertCommand request, CancellationToken cancellationToken)
    {
        string? imageFileName = null;

        if(request.ImageStream is not null && !string.IsNullOrEmpty(request.ImageUrl))
        {
            // Calling the utility service to save the image and get the stored image path or URL
           imageFileName =  await utilityService.SaveImage(
                "concerts",
                request.ImageStream,
                request.ImageUrl);
        }

        // 3. Check if the venue exists in the database
        Venue? venueExists = await unitOfWork.VenueRepository.GetByIdAsync(request.VenueId, cancellationToken);
        if (venueExists is null)
        {
            return ConcertErrors.VenueDoesNotExist;
        }

        // 4.Check if the artist exists in the database
        Artist? artistExists = await unitOfWork.ArtistRepository.GetByIdAsync(request.ArtistId, cancellationToken);
        if (artistExists is null)
        {
            return ConcertErrors.ArtistDoesNotExist;
        }

        // 5. Create a new concert entity and save it to the database
        var newConcert = new Concert
        {
            Id = Guid.CreateVersion7(),
            Title = request.Title,
            Description = request.Description,
            ImageUrl = imageFileName,
            Status = request.Status,
            DateTime = request.DateTime,
            VenueId = request.VenueId,
            ArtistId = request.ArtistId
        };
        await unitOfWork.ConcertRepository.AddAsync(newConcert, cancellationToken);

        // 6. return the result with the newly created concert's ID
        return newConcert.Id;
    }
}

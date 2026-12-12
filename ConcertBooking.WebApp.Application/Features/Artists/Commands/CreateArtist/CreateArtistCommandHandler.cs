using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Artists.ArtistErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.CreateArtist;

internal class CreateArtistCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IRequestHandler<CreateArtistCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateArtistCommand request, CancellationToken cancellationToken)
    {
        // 1. Check if the current user is authenticated
        if (!currentUser.IsAuthenticated)
        {
            return ArtistErrors.NotAuthenticated;
        }

        // 2. Check if the current user has the necessary permissions to create an artist
        if (!currentUser.IsInRole("Admin") && !currentUser.IsInRole("Manager"))
        {
            return ArtistErrors.NotAuthorized;
        }
        // 3. Check if the artist with the same stage name already exists in the database
        var artistExists = await unitOfWork.ArtistRepository.ExistsByStageNameAsync(request.StageName, cancellationToken);
        if (artistExists)
        {
            return ArtistErrors.ArtistAlreadyExists(request.StageName);
        }
        // 4. Create a new artist entity and save it to the database
        var newArtist = new Artist
        {
            Id = Guid.CreateVersion7(),
            StageName = request.StageName,
            Bio = request.Bio,
            MusicalStyle = request.MusicalStyle,
            ImageUrl = request.ImageUrl
        };
        await unitOfWork.ArtistRepository.AddAsync(newArtist, cancellationToken);

        // 5. Return the result with the newly created artist's ID
        return newArtist.Id;
    }
}

using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Artists.ArtistErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.UpdateArtist;

internal class UpdateArtistCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser)
    : IRequestHandler<UpdateArtistCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateArtistCommand request, CancellationToken cancellationToken)
    {
        // 1. Check if the current user is authenticated
        if (!currentUser.IsAuthenticated)
        {
            return ArtistErrors.NotAuthenticated;
        }

        // 2. Check if the current user has the necessary permissions to update an artist
        if (!currentUser.IsInRole("Admin") && !currentUser.IsInRole("Manager"))
        {
            return ArtistErrors.NotAuthorized;
        }

        // 3. Retrieve the existing artist from the database using the provided Id
        Artist? existingArtist = await unitOfWork.ArtistRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingArtist is null)
        {
            return ArtistErrors.ArtistNotFound(request.Id);
        }

        // 4. Update the artist's properties with the new values from the request
        existingArtist.UpdateDetails(request.StageName, request.Bio, request.MusicalStyle, request.ImageUrl);
        await unitOfWork.ArtistRepository.UpdateAsync(existingArtist, cancellationToken);

        // 5. Return a success result
        return Unit.Value;
    }
}

using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.ImageUrl;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Artists.ArtistErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.DeleteArtist;

internal class DeleteArtistCommandHandler(
    IUnitOfWork unitOfWork,
    IUtilityService utilityService)
    : IRequestHandler<DeleteArtistCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(DeleteArtistCommand request, CancellationToken cancellationToken)
    {
        // 3. Check i the artist exists in the database
        Artist? artist = await unitOfWork.ArtistRepository.GetByIdAsync(request.ArtistId, cancellationToken);
        if(artist is null)
        {
            return ArtistErrors.ArtistNotFound(request.ArtistId);
        }

        if (artist.ImageUrl != null)
        {
            await utilityService.DeleteImage("ArtistImages", artist.ImageUrl);
        }

        // 4. Delete the artist from the database
        await unitOfWork.ArtistRepository.DeleteAsync(artist, cancellationToken);
        // 5. Return a success result
        return Unit.Value;
    }
}

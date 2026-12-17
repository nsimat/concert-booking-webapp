using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.ImageUrl;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Artists.ArtistErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.UpdateArtist;

internal class UpdateArtistCommandHandler(
    IUnitOfWork unitOfWork,
    IUtilityService utilityService)
    : IRequestHandler<UpdateArtistCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateArtistCommand request, CancellationToken cancellationToken)
    {
        // 3. Retrieve the existing artist from the database using the provided Id
        Artist? existingArtist = await unitOfWork.ArtistRepository.GetByIdAsync(request.Id, cancellationToken);
        if (existingArtist is null)
        {
            return ArtistErrors.ArtistNotFound(request.Id);
        }

        var chooseImageUrl = "";

        if(request.NewImageStream is not null && !string.IsNullOrEmpty(request.NewImageUrl))
        {
            chooseImageUrl = await utilityService.EditImage(
                "ArtistImages",
                request.NewImageStream,
                request.NewImageUrl,
                existingArtist.ImageUrl ?? string.Empty
            );
        }

        // 4. Update the artist's properties with the new values from the request
        existingArtist.UpdateDetails(request.StageName, request.Bio, request.MusicalStyle, chooseImageUrl);
        await unitOfWork.ArtistRepository.UpdateAsync(existingArtist, cancellationToken);

        // 5. Return a success result
        return Unit.Value;
    }
}

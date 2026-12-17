using ConcertBooking.WebApp.Application.Contracts.Infrastructure.ImageUrl;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.UpdateConcert;

internal class UpdateConcertCommandHandler(
    IUnitOfWork unitOfWork,
    IUtilityService utilityService) : IRequestHandler<UpdateConcertCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateConcertCommand request, CancellationToken cancellationToken)
    {
        // 1. Retrieve the existing concert from the database
        Concert? existingConcert = await unitOfWork.ConcertRepository.GetByIdAsync(request.Id, cancellationToken);

        if (existingConcert == null)
        {
            return ConcertErrors.ConcertNotFound(request.Id);
        }

        // 2. Update the concert properties
        existingConcert.Title = request.Title;
        existingConcert.Description = request.Description;
        existingConcert.ImageUrl = request.NewImageUrl;
        existingConcert.Status = request.Status;
        existingConcert.DateTime = request.ConcertDate;
        existingConcert.VenueId = request.VenueId;
        existingConcert.ArtistId = request.ArtistId;

        // If a new image URL is provided, save the image and update the ImageUrl property
        if (request.NewImageStream != null && !string.IsNullOrEmpty(request.NewImageUrl))
        {
            existingConcert.ImageUrl = await utilityService.EditImage(
                "ConcertImages",
                request.NewImageStream,
                request.NewImageUrl,
                existingConcert.ImageUrl ?? string.Empty
           );
        }

        // 3. Save the changes to the database
        await unitOfWork.ConcertRepository.UpdateAsync(existingConcert, cancellationToken);

        // 4. Return success result
        return Unit.Value;
    }
}

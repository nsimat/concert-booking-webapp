using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Venues.VenueErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.DeleteVenue;

internal class DeleteVenueCommandHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteVenueCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(DeleteVenueCommand request, CancellationToken cancellationToken)
    {
        // 3. Retrieve the existing venue from the database
        Venue? existingVenue = await unitOfWork.VenueRepository.GetByIdAsync(request.VenueId, cancellationToken);
        if(existingVenue is null || existingVenue.Id != request.VenueId || existingVenue.IsDeleted)
        {
            return VenueErrors.VenueNotFound(request.VenueId);
        }

        // 4. Mark the venue as deleted and save the changes to the database
        await unitOfWork.VenueRepository.DeleteAsync(existingVenue, cancellationToken);
        return Unit.Value;
    }
}

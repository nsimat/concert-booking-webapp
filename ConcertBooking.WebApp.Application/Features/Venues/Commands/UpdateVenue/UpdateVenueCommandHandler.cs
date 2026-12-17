using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Venues.VenueErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.UpdateVenue;

internal class UpdateVenueCommandHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateVenueCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateVenueCommand request, CancellationToken cancellationToken)
    {
        // 3. Retrieve the existing venue from the database
        Venue? existingVenue = await unitOfWork.VenueRepository.GetByIdAsync(request.Id, cancellationToken);
        if(existingVenue is null || existingVenue.Id != request.Id)
        {
            return VenueErrors.VenueNotFound(request.Id);
        }

        // 4. Update the venue properties with the new values from the request
        existingVenue.UpdateDetails(
            request.Name,
            request.Address,
            request.SeatCapacity);

        // 5. Save the changes to the database
        await unitOfWork.VenueRepository.UpdateAsync(existingVenue, cancellationToken);

        // 6. Return a success result
        return Unit.Value;
    }
}

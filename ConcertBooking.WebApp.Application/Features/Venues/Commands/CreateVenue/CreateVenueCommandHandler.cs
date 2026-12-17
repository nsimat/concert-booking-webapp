using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.CreateVenue;

internal class CreateVenueCommandHandler(
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateVenueCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateVenueCommand request, CancellationToken cancellationToken)
    {
        // 3. Create a new venue entity and save it to the database
        var venue = new Venue
        {
            Name = request.Name,
            Address = request.Address,
            SeatCapacity = request.SeatCapacity
        };

        Venue addedVenue = await unitOfWork.VenueRepository.AddAsync(venue, cancellationToken);
        return addedVenue.Id;
    }
}

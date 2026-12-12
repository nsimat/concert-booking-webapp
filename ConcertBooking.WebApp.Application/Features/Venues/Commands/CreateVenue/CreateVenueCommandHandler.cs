using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Venues.VenueErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.CreateVenue;

internal class CreateVenueCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IMapper mapper) : IRequestHandler<CreateVenueCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateVenueCommand request, CancellationToken cancellationToken)
    {
        // 1. Check if the current user is authenticated
        if(!currentUser.IsAuthenticated || !Guid.TryParse(currentUser.UserId.ToString(), out _))
        {
            return VenueErrors.NotAuthenticated;
        }

        // 2. Check if the authenticated user is authorized i.e. is an admin or a manager
        if (!currentUser.IsInRole("Admin") && currentUser.IsInRole("Manager"))
        {
            return VenueErrors.Unauthorized;
        }

        // 3. Create a new venue entity and save it to the database
        var venue = new Venue()
        {
            Name = request.Name,
            Address = request.Address,
            SeatCapacity = request.SeatCapacity
        };

        Venue addedVenue = await unitOfWork.VenueRepository.AddAsync(venue, cancellationToken);
        return addedVenue.Id;
    }
}

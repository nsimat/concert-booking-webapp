using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Venues.VenueErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenuesList;

internal sealed class GetVenuesListQueryHandler(
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetVenuesListQuery, Result<List<VenueListVm>>>
{
    public async Task<Result<List<VenueListVm>>> Handle(GetVenuesListQuery request, CancellationToken cancellationToken)
    {
        // 1. Check if the current user is authenticated
        if (!currentUser.IsAuthenticated || !Guid.TryParse(currentUser.UserId.ToString(), out _))
        {
            return VenueErrors.NotAuthenticated;
        }

        // 2. Check if the authenticated user is an Admin or Manager
        if (!currentUser.IsInRole("Admin") && !currentUser.IsInRole("Manager"))
        {
            return VenueErrors.Unauthorized;
        }

        // 3. Retrieve the list of venues
        IReadOnlyList<Venue> allVenues = await unitOfWork.VenueRepository.GetAllAsync(cancellationToken);

        // 4. Map the list of venues to the ViewModel and return the result
        return mapper.Map<List<VenueListVm>>(allVenues);
    }
}

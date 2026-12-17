using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Venues.VenueErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenueDetails;

internal class GetVenueDetailQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetVenueDetailQuery, Result<VenueDetailVm>>
{
    public async Task<Result<VenueDetailVm>> Handle(GetVenueDetailQuery request, CancellationToken cancellationToken)
    {
        // 3. Retrieve the requested venue
        Venue? venue = await unitOfWork.VenueRepository.GetByIdAsync(request.Id, cancellationToken);
        if (venue is null)
        {
            return VenueErrors.VenueNotFound(request.Id);
        }

        // 4. Map the venue details to the ViewModel and return the result
        VenueDetailVm venueDetailDto = mapper.Map<VenueDetailVm>(venue);
        return venueDetailDto;
    }
}

using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Venues.VenueErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenuesList;

internal sealed class GetVenuesListQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetVenuesListQuery, Result<List<VenueListVm>>>
{
    public async Task<Result<List<VenueListVm>>> Handle(GetVenuesListQuery request, CancellationToken cancellationToken)
    {
        // 3. Retrieve the list of venues
        IReadOnlyList<Venue> allVenues = await unitOfWork.VenueRepository.GetAllAsync(cancellationToken);

        // 4. Map the list of venues to the ViewModel and return the result
        return mapper.Map<List<VenueListVm>>(allVenues);
    }
}

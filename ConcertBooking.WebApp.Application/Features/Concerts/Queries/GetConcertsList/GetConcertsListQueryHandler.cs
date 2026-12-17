using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertsList;

internal class GetConcertsListQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetConcertsListQuery, Result<List<ConcertListVm>>>
{
    public async Task<Result<List<ConcertListVm>>> Handle(GetConcertsListQuery request, CancellationToken cancellationToken)
    {
        var concerts = await unitOfWork.ConcertRepository.GetAllConcertsAsync(cancellationToken);

        List<ConcertListVm> concertVms = new List<ConcertListVm>();

        foreach (var concert in concerts)
        {
            concertVms.Add(new ConcertListVm
            {
                Id = concert.Id,
                Title = concert.Title,
                ArtistName = concert.Artist.StageName,
                VenueName = concert.Venue.Name,
                ConcertDateTime = concert.DateTime
            });
        }
        return concertVms;
    }
}

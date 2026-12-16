using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Welcome.Queries.GetHomeConcertsList;

internal class HomeConcertsQueryHandler(
    IUnitOfWork unitOfWork,
    TimeProvider dateTimeProvider)
    : IRequestHandler<HomeConcertsQuery, Result<List<HomeConcertVm>>>
{
    public async Task<Result<List<HomeConcertVm>>> Handle(HomeConcertsQuery request, CancellationToken cancellationToken)
    {
        DateTimeOffset currentDate = dateTimeProvider.GetUtcNow();
        IReadOnlyList<Concert> concerts = await unitOfWork.ConcertRepository.GetAllAsync(cancellationToken);

        var concertVms = concerts
            .Where(concert => concert.DateTime >= currentDate)
            .Select(concert => new HomeConcertVm
        {
            ConcertId = concert.Id,
            ConcertName = concert.Title,
            ArtistName = concert.Artist.StageName,
            ConcertImage = concert.ImageUrl,
            Description = concert.Description is { Length: > 100 }
                ? concert.Description.Substring(0, 100)
                : concert.Description
        }).ToList();
        return concertVms;
    }
}

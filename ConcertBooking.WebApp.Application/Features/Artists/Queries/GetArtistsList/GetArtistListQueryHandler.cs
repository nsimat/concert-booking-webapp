using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistsList;

internal class GetArtistListQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<GetArtistListQuery, Result<List<ArtistListVm>>>
{
    public async Task<Result<List<ArtistListVm>>> Handle(GetArtistListQuery request, CancellationToken cancellationToken)
    {
        // 0. Don't need to check or authentication.authorization here, as any user can view the list of artists.
        // 1. retrieve the list of artists from the database.
        IReadOnlyList<Artist> artists = await unitOfWork.ArtistRepository.GetAllAsync(cancellationToken);

        // 2. Map the list o artists to the ArtistListVm and return the result.
        List<ArtistListVm> artistsListVm = mapper.Map<List<ArtistListVm>>(artists);
        return artistsListVm;
    }
}

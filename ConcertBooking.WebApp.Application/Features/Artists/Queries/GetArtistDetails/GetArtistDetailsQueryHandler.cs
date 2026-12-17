using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Artists.ArtistErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;
using MediatR.Pipeline;

namespace ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistDetails;

internal class GetArtistDetailsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetArtistDetailsQuery, Result<ArtistDetailsVm>>
{
    public async Task<Result<ArtistDetailsVm>> Handle(GetArtistDetailsQuery request, CancellationToken cancellationToken)
    {
        // 0. Don't need to check for authentication/authorization here, as any user can view artist details.
        // 1. Retrieve the artist from the database using the provided artistId.
        Artist? artist = await unitOfWork.ArtistRepository.GetByIdAsync(request.ArtistId, cancellationToken);
        if (artist is null)
        {
            return ArtistErrors.ArtistNotFound(request.ArtistId);
        }

        // 2. Map the artist entity to the ArtistDetailsVm and return the result.
        ArtistDetailsVm artistDetailsVm = mapper.Map<ArtistDetailsVm>(artist);
        return artistDetailsVm;
    }
}

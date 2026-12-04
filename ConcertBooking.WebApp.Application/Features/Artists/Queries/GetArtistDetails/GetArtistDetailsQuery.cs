using ConcertBooking.WebApp.Application.Common;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistDetails;

public class GetArtistDetailsQuery : IRequest<Result<ArtistDetailsVm>>
{
    
}
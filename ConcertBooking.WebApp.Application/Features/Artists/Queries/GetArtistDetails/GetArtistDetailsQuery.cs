using ConcertBooking.WebApp.Application.Common;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistDetails;

public sealed record GetArtistDetailsQuery(Guid artistId) : IRequest<Result<ArtistDetailsVm>>;

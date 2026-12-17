using ConcertBooking.WebApp.Application.Common;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistDetails;

public sealed record GetArtistDetailsQuery(Guid ArtistId) : IRequest<Result<ArtistDetailsVm>>;

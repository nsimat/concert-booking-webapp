using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistsList;

public sealed record GetArtistListQuery() : IRequest<Result<List<ArtistListVm>>>;

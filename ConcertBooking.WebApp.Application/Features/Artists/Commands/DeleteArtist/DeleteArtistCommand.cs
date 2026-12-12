using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.DeleteArtist;

public sealed record DeleteArtistCommand(Guid ArtistId) : IRequest<Result<Unit>>;

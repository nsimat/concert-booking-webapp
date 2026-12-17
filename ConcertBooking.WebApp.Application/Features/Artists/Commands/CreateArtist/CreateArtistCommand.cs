using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.CreateArtist;

public sealed record CreateArtistCommand(
    string StageName,
    string? Bio,
    MusicalStyle MusicalStyle,
    Stream? ImageStream,
    string? ImageUrl)
    : IRequest<Result<Guid>>;

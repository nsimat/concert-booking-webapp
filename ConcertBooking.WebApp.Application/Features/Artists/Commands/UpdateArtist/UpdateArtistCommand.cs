using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.UpdateArtist;

public sealed record UpdateArtistCommand(
    Guid Id,
    string StageName,
    string? Bio,
    MusicalStyle MusicalStyle,
    Stream? NewImageStream,
    string? NewImageUrl)
    : IRequest<Result<Unit>>;

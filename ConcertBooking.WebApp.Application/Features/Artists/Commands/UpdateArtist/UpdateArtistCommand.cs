using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.UpdateArtist;

public sealed record UpdateArtistCommand(
    Guid Id,
    string StageName,
    string? Bio,
    MusicalStyle MusicalStyle,
    string? ImageUrl)
    : IRequest<Result<Unit>>;

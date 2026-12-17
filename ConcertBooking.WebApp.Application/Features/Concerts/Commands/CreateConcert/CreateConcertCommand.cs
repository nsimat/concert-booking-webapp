using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.CreateConcert;

public sealed record CreateConcertCommand(
    string Title,
    string? Description,
    Stream? ImageStream,
    string? ImageUrl,
    ConcertStatus Status,
    DateTimeOffset DateTime,
    Guid VenueId,
    Guid ArtistId)
    : IRequest<Result<Guid>>;

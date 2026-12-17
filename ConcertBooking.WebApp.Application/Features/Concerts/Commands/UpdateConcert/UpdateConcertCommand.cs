using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.UpdateConcert;

public sealed record UpdateConcertCommand(
    Guid Id,
    string Title,
    string? Description,
    Stream? NewImageStream,
    string? NewImageUrl,
    ConcertStatus Status,
    DateTimeOffset ConcertDate,
    Guid VenueId,
    Guid ArtistId)
    : IRequest<Result<Unit>>;

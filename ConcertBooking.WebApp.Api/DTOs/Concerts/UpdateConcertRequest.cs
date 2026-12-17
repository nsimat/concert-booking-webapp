using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Api.DTOs.Concerts;

public sealed record UpdateConcertRequest(// à revoir
    string Title,
    string? Description,
    string? ImageUrl,
    ConcertStatus Status,
    DateTimeOffset ConcertDate,
    Guid VenueId,
    Guid ArtistId);

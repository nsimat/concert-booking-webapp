using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Api.Contracts.Artists;

public class CreateArtistRequest
{
    public required string StageName { get; set; }
    public string? Bio { get; set; }
    public MusicalStyle MusicalStyle { get; set; }
    public string? ImageUrl { get; set; }
}

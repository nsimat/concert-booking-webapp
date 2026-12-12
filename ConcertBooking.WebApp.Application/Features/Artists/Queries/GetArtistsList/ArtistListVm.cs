using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistsList;

public class ArtistListVm
{
    public Guid Id { get; set; }
    public required string StageName { get; set; }
    public string? Bio { get; set; }
    public MusicalStyle MusicalStyle { get; set; }
    public string? ImageUrl { get; set; }
}

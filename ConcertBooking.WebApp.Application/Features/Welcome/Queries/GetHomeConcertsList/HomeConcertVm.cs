namespace ConcertBooking.WebApp.Application.Features.Welcome.Queries.GetHomeConcertsList;

public class HomeConcertVm
{
    public required Guid ConcertId { get; set; }
    public required string ConcertName { get; set; }
    public required string ArtistName { get; set; }
    public string? ConcertImage { get; set; }
    public string? Description { get; set; }
}

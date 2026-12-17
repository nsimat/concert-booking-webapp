namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertsList;

public class ConcertListVm
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public DateTimeOffset ConcertDateTime { get; set; }
    public string VenueName { get; set; }
    public string ArtistName { get; set; }
}

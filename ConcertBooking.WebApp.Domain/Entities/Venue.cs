using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Domain.Entities;

// A venue (1) ------> * (Concert)
/// <summary>
/// Represents a venue in the concert booking domain, which can host multiple concerts.
/// Each venue has a name, address, and seat capacity, and it maintains a collection of concerts associated with it.
/// The entity includes audit information inherited from the domain auditing base class.
/// </summary>
public sealed class Venue : AuditableEntity
{
    public string Name { get; set; }
    public string Address { get; set; }
    public int SeatCapacity { get; set; }
    public ICollection<Concert> Concerts { get; init; } = new HashSet<Concert>();

    // Constructor for creating a new venue with specified details
    public Venue()
    {
    }
    public Venue(string name, string address, int seatCapacity)
    {
        Id = Guid.CreateVersion7();
        Name = name;
        Address = address;
        SeatCapacity = seatCapacity;
    }

    // Business Rule: The seat capacity of a venue must be a positive integer, ensuring that the venue can accommodate a valid number of attendees for concerts.
    // Business methods
    public void UpdateDetails(string name, string address, int seatCapacity)
    {
        Name = name;
        Address = address;
        SeatCapacity = seatCapacity;
    }
}
// Domain role/Busines rule: It dictates the maximum ticket cap available for a given concert to prevent overbooking.

using System.ComponentModel.DataAnnotations;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Domain.Entities;

// One artist: (1) -----> (*): Concerts
public sealed class Artist: AuditableEntity
{
    public string StageName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public MusicalStyle MusicalStyle { get; set; }
    public string? ImageUrl { get; set; }
    public ICollection<Concert> Concerts { get; set; } = new HashSet<Concert>();

    // Constructors
    public Artist()
    {

    }

    public Artist(string stageName, string? bio, MusicalStyle musicalStyle, string? imageUrl)
    {
        StageName = stageName;
        Bio = bio;
        MusicalStyle = musicalStyle;
        ImageUrl = imageUrl;
    }

    // Business Methods
    public void UpdateDetails(string stageName, string? bio, MusicalStyle musicalStyle, string? imageUrl)
    {
        StageName = stageName;
        Bio = bio;
        MusicalStyle = musicalStyle;
        ImageUrl = imageUrl;
    }
}
//Rôle métier: Enables categorization, user search, and schedule management.

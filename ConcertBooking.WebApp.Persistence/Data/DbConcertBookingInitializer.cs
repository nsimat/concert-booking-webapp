using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.WebApp.Persistence.Data;

public static class DbConcertBookingInitializer
{
    internal static async Task SeedConcertBookingAsync(ConcertBookingDbContext context,
        CancellationToken cancellationToken)
    {
        var artistId1 = Guid.Parse("d1c5f103-d512-4cb1-ac9e-288816027769");
        var artistId2 = Guid.Parse("a21e958c-1a1f-48dc-b171-48387fcfe003");
        var concertId1 = Guid.Parse("a21e958c-1a1f-48dc-b171-48387fcfe001");
        var concertId2 = Guid.Parse("71160060-2088-4333-aa24-d0a148f6e451");
        var venueId = Guid.Parse("eae20c40-793a-40eb-8e24-8dda247302dc");
        var ticketId = Guid.Parse("5270ded3-95e3-4246-bad1-ba5c0f110044");


        if (!await context.Artists.AnyAsync(cancellationToken))
        {
            context.Artists.AddRange(
                new Artist
                {
                    Id = artistId1,
                    StageName = "The Rockers Wailer",
                    MusicalStyle = MusicalStyle.RockAndMetal
                },
                new Artist
                {
                    Id = artistId2,
                    StageName = "Jazz Masters",
                    MusicalStyle = MusicalStyle.JazzAndBlues
                });

            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.Venues.AnyAsync(cancellationToken))
        {
            context.Venues.Add(
                new Venue
                {
                    Id = venueId,
                    Name = "Grand Arena of Brussels",
                    Address = "123 Main Street, Cityville",
                    SeatCapacity = 1000
                });

            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.Concerts.AnyAsync(cancellationToken))
        {
            context.Concerts.AddRange(
                new Concert
                {
                    Id = concertId1,
                    Title = "Rock Concert",
                    DateTime = new DateTime(2027, 6, 15),
                    VenueId = venueId,
                    AvailableSeats = 1000,
                    ArtistId = artistId1
                },
                new Concert
                {
                    Id = concertId2,
                    Title = "Jazz Night",
                    DateTime = new DateTime(2027, 5, 20),
                    VenueId = venueId,
                    AvailableSeats = 500,
                    ArtistId = artistId2
                }
            );

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
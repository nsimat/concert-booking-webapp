using ConcertBooking.WebApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConcertBooking.WebApp.Persistence.Configurations;

internal class ConcertConfiguration : IEntityTypeConfiguration<Concert>
{
    public void Configure(EntityTypeBuilder<Concert> entity)
    {
        entity.ToTable("Concert");

        entity.HasKey(c => c.Id);

        entity.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(c => c.Description)
            .HasMaxLength(200);

        entity.Property(c => c.ImageUrl)
            .HasMaxLength(200);

        entity.Property(c => c.TicketPrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        entity.Property(c => c.Status)
            .HasConversion<string>()
            .IsRequired();

        entity.Property(c => c.DateTime)
            .IsRequired();

        entity.HasOne(c => c.Venue)
            .WithMany(v => v.Concerts)
            .HasForeignKey(c => c.VenueId)
            .IsRequired();

        entity.HasOne(c => c.Artist)
            .WithMany(a => a.Concerts)
            .HasForeignKey(c => c.ArtistId)
            .IsRequired();

        entity.HasMany(c => c.Bookings)
            .WithOne(b => b.Concert)
            .HasForeignKey(b => b.ConcertId);

        entity.HasMany(c => c.Tickets)
            .WithOne(t => t.Concert)
            .HasForeignKey(t => t.ConcertId);

        // insert seed data with HasData()
    }
}

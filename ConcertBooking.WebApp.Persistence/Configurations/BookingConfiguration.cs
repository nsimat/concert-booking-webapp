using ConcertBooking.WebApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConcertBooking.WebApp.Persistence.Configurations;

internal class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> entity)
    {
        entity.ToTable("Booking");
        entity.HasKey(b => b.Id);
        entity.Property(b => b.BookingDate)
            .IsRequired();
        entity.Property(b => b.ConcertId)
            .IsRequired();
        entity.Property(b => b.CustomerId)
            .IsRequired();
        entity.Property(b => b.Status)
            .HasConversion<string>()
            .IsRequired();

        entity.HasOne(b => b.Concert)
            .WithMany(b => b.Bookings)
            .HasForeignKey(b => b.ConcertId);

        entity.HasOne(b => b.Customer)
            .WithMany(a => a.Bookings)
            .HasForeignKey(b => b.CustomerId);

        entity.HasMany(b => b.Tickets)
            .WithOne(t => t.Booking)
            .HasForeignKey(t => t.BookingId);

        // insert seed date with HasData()
    }
}

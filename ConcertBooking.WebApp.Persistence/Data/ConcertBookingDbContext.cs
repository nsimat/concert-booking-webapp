using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.WebApp.Persistence.Data;

public class ConcertBookingDbContext(
    DbContextOptions<ConcertBookingDbContext> options, 
    TimeProvider timeProvider)
    : DbContext(options)
{
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Concert> Concerts { get; set; }
    public DbSet<Artist> Artists { get; set; }
    public DbSet<Venue> Venues { get; set; }
    public DbSet<Ticket> Tickets { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("ConcertBookingMgt");
        builder.ApplyConfigurationsFromAssembly(typeof(ConcertBookingDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = timeProvider.GetUtcNow();
                    entry.Entity.CreatedBy = "System";
                    break;
                case EntityState.Modified:
                    entry.Entity.LastModifiedAt = timeProvider.GetUtcNow();
                    entry.Entity.LastModifiedBy = "System";
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.DeletedAt = timeProvider.GetUtcNow();
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedBy = "System";
                    break;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
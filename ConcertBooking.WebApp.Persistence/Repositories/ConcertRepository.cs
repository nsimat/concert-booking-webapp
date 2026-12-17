using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.WebApp.Persistence.Repositories;

public class ConcertRepository(ConcertBookingDbContext dbContext)
    : BaseRepository<Concert>(dbContext), IConcertRepository
{
    public override Task<Concert?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return DbContext.Concerts
            .Include(c => c.Artist)
            .Include(c => c.Venue)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<List<Concert>> GetAllConcertsAsync(CancellationToken cancellationToken = default)
    {
        List<Concert> concerts = await DbContext.Concerts
            .Include(c => c.Artist)
            .Include(c => c.Venue)
            .ToListAsync(cancellationToken);

        return concerts;
    }

    public void UpdateConcert(Concert concert) => DbContext.Concerts.Update(concert).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
}

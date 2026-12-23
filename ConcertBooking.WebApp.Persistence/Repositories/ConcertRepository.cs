using ConcertBooking.WebApp.Application.Common;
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

    public async Task<PagedResult<Concert>> GetConcertsBySearchCriteriaAsync(
        string searchTerm,
        string style,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Concert> query = DbContext.Concerts
            .Include(c => c.Artist)
            .Include(c => c.Venue)
            .AsQueryable();


        var totalCount = 0;
        List<Concert> items;

        if(string.IsNullOrWhiteSpace(searchTerm) && string.IsNullOrWhiteSpace(style))
        {
            // 1. Count the total number of concerts that match the search criteria
            totalCount = await DbContext.Concerts.CountAsync(cancellationToken);

            // 2. Retrieve the concerts that match the search criteria with pagination
            items = await DbContext.Concerts
                .Include(c => c.Artist)
                .Include(c => c.Venue)
                .OrderBy(c => c.Id)
                .ThenBy(c => c.Title)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        }
        else
        {
            // 1. Count the total number of concerts that match the search criteria
            totalCount = await query
                .Where(c => c.Title.Contains(searchTerm) || c.Artist.MusicalStyle.ToString().Contains(style))
                .CountAsync(cancellationToken);

            // 2. Retrieve the concerts that match the search criteria with pagination
            items = await query
                .Where(c => c.Title.Contains(searchTerm) || c.Artist.MusicalStyle.ToString().Contains(style))
                .OrderBy(c => c.Id)
                .ThenBy(c => c.Title)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        }

        // 3. Return the paged result
        var result = new PagedResult<Concert>(items, totalCount, pageNumber, pageSize);
        return result;
    }

    public void UpdateConcert(Concert concert) => DbContext.Concerts.Update(concert).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
}

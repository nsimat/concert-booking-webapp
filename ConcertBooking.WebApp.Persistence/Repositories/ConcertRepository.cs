using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Persistence.Data;

namespace ConcertBooking.WebApp.Persistence.Repositories;

public class ConcertRepository(ConcertBookingDbContext dbContext)
    : BaseRepository<Concert>(dbContext), IConcertRepository
{
    public void UpdateConcert(Concert concert) => DbContext.Concerts.Update(concert).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
}

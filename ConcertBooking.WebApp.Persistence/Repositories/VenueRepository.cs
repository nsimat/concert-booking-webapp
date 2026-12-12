using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.WebApp.Persistence.Repositories;

public class VenueRepository(ConcertBookingDbContext dbContext)
    : BaseRepository<Venue>(dbContext), IVenueRepository
{
    public void UpdateVenue(Venue venue) => DbContext.Venues.Update(venue).State = EntityState.Modified;
}

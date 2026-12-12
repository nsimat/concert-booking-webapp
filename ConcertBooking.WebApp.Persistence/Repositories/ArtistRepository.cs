using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.WebApp.Persistence.Repositories;

public class ArtistRepository(ConcertBookingDbContext dbContext)
    : BaseRepository<Artist>(dbContext), IArtistRepository
{
    public void UpdateArtist(Artist artist) => DbContext.Artists.Update(artist).State = EntityState.Modified;
    public async Task<bool> ExistsByStageNameAsync(string stageName, CancellationToken cancellationToken) => await DbContext.Artists.AnyAsync(a => a.StageName == stageName, cancellationToken);
}

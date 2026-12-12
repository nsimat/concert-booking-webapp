using ConcertBooking.WebApp.Domain.Entities;

namespace ConcertBooking.WebApp.Application.Contracts.Persistence;

public interface IArtistRepository : IAsyncRepository<Artist>
{
    void UpdateArtist(Artist artist);
    Task<bool> ExistsByStageNameAsync(string stageName, CancellationToken cancellationToken);
}

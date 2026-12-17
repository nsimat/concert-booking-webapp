using ConcertBooking.WebApp.Domain.Entities;

namespace ConcertBooking.WebApp.Application.Contracts.Persistence;

public interface IConcertRepository : IAsyncRepository<Concert>
{
    Task<List<Concert>> GetAllConcertsAsync(CancellationToken cancellationToken = default);
    void UpdateConcert(Concert concert);
}

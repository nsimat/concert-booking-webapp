using ConcertBooking.WebApp.Application.Common;
using ConcertBooking.WebApp.Domain.Entities;

namespace ConcertBooking.WebApp.Application.Contracts.Persistence;

public interface IConcertRepository : IAsyncRepository<Concert>
{
    Task<List<Concert>> GetAllConcertsAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<Concert>> GetConcertsBySearchCriteriaAsync(string searchTerm, string style, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    void UpdateConcert(Concert concert);
}

using ConcertBooking.WebApp.Domain.Entities;

namespace ConcertBooking.WebApp.Application.Contracts.Persistence;

public interface ITicketRepository : IAsyncRepository<Ticket>
{
    Task AddTicketsAsync(Ticket ticket, string barcode, CancellationToken cancellationToken = default);

    Task<IEnumerable<string>> GetBookedTicketsForConcert(Guid concertId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Booking>> GetBookingsForUser(Guid userId, CancellationToken cancellationToken = default);
}

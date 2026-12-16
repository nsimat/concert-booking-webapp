using ConcertBooking.WebApp.Domain.Entities;

namespace ConcertBooking.WebApp.Application.Contracts.Persistence;

public interface ITicketRepository : IAsyncRepository<Ticket>
{
    //IEnumerable<int> GetBookedTickets(Guid concertId);
    //IEnumerable<Booking> GetBookings(Guid customerId);
    Task<IEnumerable<int>> GetBookedTicketsForConcert(Guid concertId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Booking>> GetBookingsForUser(Guid userId, CancellationToken cancellationToken = default);
}

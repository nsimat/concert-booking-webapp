using ConcertBooking.WebApp.Domain.Entities;

namespace ConcertBooking.WebApp.Application.Contracts.Persistence;

public interface ITicketRepository : IAsyncRepository<Ticket>
{
    // IEnumerable<int> GetBookedTicketsForConcert(Guid concertId);
    // IEnumerable<Booking> GetBookingsForUser(Guid userId);
}

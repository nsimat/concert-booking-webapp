using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.WebApp.Persistence.Repositories;

public class TicketRepository(ConcertBookingDbContext dbContext) : BaseRepository<Ticket>(dbContext), ITicketRepository
{
    public async Task AddTicketsAsync(Ticket ticket, string barcode, CancellationToken cancellationToken = default)
    {
        ticket.TicketNumber = barcode;
        await DbContext.Tickets.AddAsync(ticket, cancellationToken);
        await DbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<string>> GetBookedTicketsForConcert(Guid concertId,
        CancellationToken cancellationToken = default)
    {
        List<string> bookedSeatNumbers = await DbContext.Tickets
            .Include(t => t.Booking)
            .Where(t => t.Booking.ConcertId == concertId && t.IsBooked)
            .Select(t => t.SeatNumber)
            .ToListAsync(cancellationToken);

        return bookedSeatNumbers;
    }

    public async Task<IEnumerable<Booking>> GetBookingsForUser(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        List<Booking> bookings =  await DbContext.Bookings
            .Include(b => b.Concert)
            .Include(b => b.Tickets)
            .Where(b => b.CustomerId == userId)
            .ToListAsync(cancellationToken);

        return bookings;
    }
}

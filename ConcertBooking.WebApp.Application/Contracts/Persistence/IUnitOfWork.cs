using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Application.Contracts.Persistence;

public interface IUnitOfWork
{
    // Repository properties
    IArtistRepository ArtistRepository { get; }
    IBookingRepository BookingRepository { get; }
    IConcertRepository ConcertRepository { get; }
    ICustomerRepository CustomerRepository { get; }
    ITicketRepository TicketRepository { get; }
    IVenueRepository VenueRepository { get; }

    // Transaction management methods
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task<Result> CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task<Result> RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

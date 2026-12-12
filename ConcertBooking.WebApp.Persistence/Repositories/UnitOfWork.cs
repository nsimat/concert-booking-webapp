using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Persistence.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace ConcertBooking.WebApp.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    // Private fields
    private readonly ConcertBookingDbContext _context;
    private IDbContextTransaction? _transaction;

    // Constructor
    public UnitOfWork(ConcertBookingDbContext context)
    {
        _context = context;
        ArtistRepository = new ArtistRepository(_context);
        BookingRepository = new BookingRepository(_context);
        ConcertRepository = new ConcertRepository(_context);
        CustomerRepository = new CustomerRepository(_context);
        TicketRepository = new TicketRepository(_context);
        VenueRepository = new VenueRepository(_context);
    }

    // Repository properties
    public IArtistRepository ArtistRepository { get; private set; }
    public IBookingRepository BookingRepository { get; private set; }
    public IConcertRepository ConcertRepository { get; private set; }
    public ICustomerRepository CustomerRepository { get; private set; }
    public ITicketRepository TicketRepository { get; private set; }
    public IVenueRepository VenueRepository { get; private set; }

    // Transaction management methods
    /// <summary>
    /// Saves all changes made in the context to the database asynchronously.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    /// <summary>
    /// Begins a new database transaction asynchronously.
    /// This method initializes a new transaction that can be committed or rolled back later.
    /// If a transaction is already in progress, it will be disposed before starting a new one.
    /// </summary>
    /// <param name="cancellationToken"></param>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        => _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

    /// <summary>
    /// Commits the current database transaction asynchronously.
    /// If an error occurs during the commit, the transaction will be rolled back to maintain data integrity.
    /// After committing or rolling back, the transaction is disposed and set to null to free up resources.
    /// </summary>
    /// <param name="cancellationToken"></param>
    public async Task<Result> CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return new Error(
                "Transaction.Error",
                "No transaction in progress to commit.",
                ErrorType.InternalServerError);
        }

        await _transaction.CommitAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;

        return Result.Success();
    }

    /// <summary>
    /// Rolls back the current database transaction asynchronously.
    /// This method is used to revert all changes made during the transaction in case of an error or if the operation needs to be canceled.
    /// After rolling back, the transaction is disposed and set to null to free up resources.
    /// </summary>
    /// <param name="cancellationToken"></param>
    public async Task<Result> RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return new Error(
                "Transaction.Error",
                "No transaction in progress to roll back.",
                ErrorType.InternalServerError);
        }

        await _transaction.RollbackAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;

        return Result.Success();
    }
}

using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Persistence.Data;

namespace ConcertBooking.WebApp.Persistence.Repositories;

public class CustomerRepository(ConcertBookingDbContext dbContext)
    : BaseRepository<Customer>(dbContext), ICustomerRepository
{
    public async Task<Customer?> GetByApplicationUserIdAsync(Guid applicationUserId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Customers.FindAsync(applicationUserId, cancellationToken);
    }
}

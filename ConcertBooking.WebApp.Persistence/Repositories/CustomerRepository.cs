using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.WebApp.Persistence.Repositories;

public class CustomerRepository(ConcertBookingDbContext dbContext)
    : BaseRepository<Customer>(dbContext), ICustomerRepository
{
    public async Task<Customer?> GetByApplicationUserIdAsync(Guid applicationUserId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Customers.FindAsync(applicationUserId, cancellationToken);
    }
}

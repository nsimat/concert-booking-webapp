using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Bookings.BookingErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Queries.GetBookingsList;

internal sealed class GetBookingsListQueryHandler(
    ICurrentUserService currentUser,
    IBookingRepository bookingRepository,
    ICustomerRepository customerRepository,
    IMapper mapper)
    : IRequestHandler<GetBookingsListQuery, Result<List<BookingListVm>>>
{
    public async Task<Result<List<BookingListVm>>> Handle(GetBookingsListQuery request, CancellationToken cancellationToken)
    {
        // 1. Check if the current user is authenticated
        if (!currentUser.IsAuthenticated ||
            !Guid.TryParse(currentUser.UserId.ToString(), out Guid applicationUserId))
        {
            return BookingErrors.NotAuthenticated;
        }

        Customer? customer = await customerRepository.GetByApplicationUserIdAsync(applicationUserId, cancellationToken);
        if (customer is null)
        {
            return BookingErrors.CustomerNotFound;
        }

        // 2. Only bookings related to the customer are retrieved
        IReadOnlyList<Booking> allBookings = await bookingRepository.GetBookingsForCustomerAsync(customer.Id, cancellationToken);

        // 3. returns the list of customer's bookings
        return mapper.Map<List<BookingListVm>>(allBookings);
        //return Result<List<BookingListVm>>.Success(mapper.Map<List<BookingListVm>>(allBookings));
    }
}

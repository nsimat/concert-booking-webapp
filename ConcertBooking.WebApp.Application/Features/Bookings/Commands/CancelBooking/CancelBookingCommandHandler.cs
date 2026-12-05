using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Bookings.BookingErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Commands.CancelBooking;

internal sealed class CancelBookingCommandHandler(
    IBookingRepository bookingRepository,
    ICustomerRepository customerRepository,
    ICurrentUserService currentUser)
    : IRequestHandler<CancelBookingCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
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

        Booking? bookingToCancel = await bookingRepository.GetByIdAsync(request.BookingId, cancellationToken);
        if (bookingToCancel is null || bookingToCancel.CustomerId != customer.Id)
        {
            return BookingErrors.BookingNotFound(request.BookingId);
        }

        Result result = bookingToCancel.Cancel();
        if (result.IsFailure)
        {
            return result.Error;
        }

        await bookingRepository.UpdateAsync(bookingToCancel, cancellationToken);
        return Unit.Value;
    }
}

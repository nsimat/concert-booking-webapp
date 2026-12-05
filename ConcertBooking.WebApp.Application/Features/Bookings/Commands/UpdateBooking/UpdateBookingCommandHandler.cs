using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Bookings.BookingErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Commands.UpdateBooking;

internal sealed class UpdateBookingCommandHandler(
    IBookingRepository bookingRepository,
    ICustomerRepository customerRepository,
    IConcertRepository concertRepository,
    ICurrentUserService currentUser,
    TimeProvider timeProvider)
    : IRequestHandler<UpdateBookingCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateBookingCommand request, CancellationToken cancellationToken)
    {
        // Input validation (ConcertId not empty) has already been done by ValidationBehavior.

        // 1. Check if the current user is authenticated
        if (!currentUser.IsAuthenticated || !Guid.TryParse(currentUser.UserId.ToString(), out var applicationUserId))
        {
            return BookingErrors.NotAuthenticated;
        }

        Customer? customer = await customerRepository.GetByApplicationUserIdAsync(applicationUserId, cancellationToken);
        if (customer is null)
        {
            return BookingErrors.CustomerNotFound;
        }

        // 2. Check the Business rules: Check if the booking exists and belongs to the authenticated customer
        Booking? bookingToUpdate = await bookingRepository.GetByIdWithTicketsAsync(request.BookingId, cancellationToken);
        if (bookingToUpdate is null || bookingToUpdate.CustomerId != customer.Id)
        {
            return BookingErrors.BookingNotFound(request.BookingId);
        }

        // 3. Check the Business rules: Ensure the concert exists and is not in the past
        Concert? concert = await concertRepository.GetByIdAsync(request.ConcertId, cancellationToken);
        if (concert is null)
        {
            return BookingErrors.ConcertNotFound(request.ConcertId);
        }

        if (concert.Status is ConcertStatus.Canceled or ConcertStatus.SoldOut)
        {
            return BookingErrors.ConcertNotBookable(concert.Id, concert.Status);
        }

        // Status, date and ticket rules are enforced by the aggregate
        Result result = bookingToUpdate.ChangeConcert(concert.Id, concert.DateTime, timeProvider.GetUtcNow());
        if (result.IsFailure)
        {
            return result.Error;
        }

        // 4. Update the booking and save changes to the database
        await bookingRepository.UpdateAsync(bookingToUpdate, cancellationToken);

        // 5. Success: return a successful result
        return Unit.Value;
    }
}

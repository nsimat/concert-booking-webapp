using ConcertBooking.WebApp.Application.Contracts.Infrastructure.BarCode;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Messaging;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Bookings.BookingErrorsCatalog;
using ConcertBooking.WebApp.Application.Models.Mail;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Commands.CreateBooking;

internal sealed class CreateBookingCommandHandler(
    IUnitOfWork unitOfWork,
    IBarcodeService barcodeService,
    ICustomerRepository customerRepository,
    ICurrentUserService currentUser,
    IEmailService emailService,
    TimeProvider timeProvider,
    ILogger<CreateBookingCommandHandler> logger)
    : IRequestHandler<CreateBookingCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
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

        // 2. Check the Business rules: Ensure the concert exists and is not in the past
        Concert? concert = await unitOfWork.ConcertRepository.GetByIdAsync(request.ConcertId, cancellationToken);
        if (concert is null)
        {
            return BookingErrors.ConcertNotFound(request.ConcertId);
        }

        if(concert.Status != ConcertStatus.Scheduled)
        {
            return BookingErrors.ConcertNotBookable(concert.Id, concert.Status);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        if (concert.DateTime <= now)
        {
            return BookingErrors.ConcertAlreadyTookPlace(concert.Id);
        }

        // 3. create a transaction to ensure that the booking and tickets are created atomically
        await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // 4. Persistence: create a new booking and save it to the database
            var booking = new Booking
            {
                ConcertId = request.ConcertId,
                CustomerId = customer.Id,
                BookingDate = now,
                Status = BookingStatus.Pending,
                SeatsReserved = request.SelectedSeats.Count
            };
            booking = await unitOfWork.BookingRepository.AddAsync(booking, cancellationToken);

            // 5. Create a ticket for each selected seat and save it to the database
            foreach (var ticket in request.SelectedSeats.Select(seat => new Ticket
                     {
                         BookingId = booking.Id,
                         ConcertId = request.ConcertId,
                         CustomerId = customer.Id,
                         SeatNumber = seat,
                         Price = concert.TicketPrice,
                         IsBooked = true
                     }))
            {
                var ticketNumber = await barcodeService.GenerateBarcodeAsync(customer.Email, cancellationToken); // Generate a unique barcode for the ticket
                await unitOfWork.TicketRepository.AddTicketsAsync(ticket, ticketNumber, cancellationToken);
            }

            // 6. Notification (using the principe of best effort: an email failure must not fail the booking creation)
            await NotifyCustomerAsync(customer, booking, cancellationToken);

            // 7. Commit the transaction to persist the booking and tickets in the database
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            // 7. Success: return the ID of the newly created booking
            return booking.Id;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            logger.LogWarning("Failed to create booking for concert {ConcertId}", request.ConcertId);
            throw;
        }
    }

    private async Task NotifyCustomerAsync(Customer customer, Booking booking, CancellationToken cancellationToken)
    {
        var email = new Email
        {
            To = customer.Email,
            Subject = "Your booking has been created",
            Body = $"Your booking {booking.Id} was created on {booking.BookingDate:f}. " +
                   "It will be confirmed once payment has been received."
        };

        try
        {
            await emailService.SendEmailAsync(email, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Failed to send booking creation email for booking {BookingId}", booking.Id);
        }
    }
}

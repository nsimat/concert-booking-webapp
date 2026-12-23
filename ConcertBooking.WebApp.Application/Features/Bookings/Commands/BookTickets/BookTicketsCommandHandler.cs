using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.DTOs;
using ConcertBooking.WebApp.Application.Features.Bookings.BookingErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Commands.BookTickets;

internal class BookTicketsCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    TimeProvider dateTimeProvider,
    IMapper mapper)
    : IRequestHandler<BookTicketsCommand, Result<BookingDto>>
{
    public async Task<Result<BookingDto>> Handle(BookTicketsCommand request, CancellationToken cancellationToken)
    {
        // 1. Retrieve the current user ID
        Guid? userId = currentUser.UserId;

        if (userId is null)
        {
            return BookingErrors.NotAuthenticated;
        }
        // 2. Create a new booking for the specified concert and selected seats
        var booking = new Booking
        {
            ConcertId = request.ConcertId,
            CustomerId = userId.Value,
            BookingDate = dateTimeProvider.GetUtcNow(),
            Status = BookingStatus.Pending
        };

        foreach (Ticket ticket in request
                     .SelectedSeats
                     .Select(seat => new Ticket
                 {
                     SeatNumber = seat,
                     BookingId = booking.Id
                 }))
        {
            booking.Tickets.Add(ticket);
        }

        await unitOfWork.BookingRepository.AddAsync(booking, cancellationToken);

        // 4. Return the booking details as a BookingDto object wrapped in a Result
        return mapper.Map<BookingDto>(booking);
    }
}

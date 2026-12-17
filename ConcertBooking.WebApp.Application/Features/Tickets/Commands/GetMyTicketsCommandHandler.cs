using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Tickets.TicketErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Tickets.Commands;

internal class GetMyTicketsCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser)
    : IRequestHandler<GetMyTicketsCommand, Result<List<BookingVm>>>
{
    public async Task<Result<List<BookingVm>>> Handle(GetMyTicketsCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        if (userId is null)
        {
            return TicketErrors.NotAuthenticated;
        }

        IEnumerable<Booking> bookings =await unitOfWork.TicketRepository
            .GetBookingsForUser(userId.Value, cancellationToken);

        var bookingVms = bookings.Select(booking => new BookingVm
        {
            BookingId = booking.Id,
            BookingDate = booking.BookingDate,
            ConcertName = booking.Concert.Title,
            Tickets = booking.Tickets.Select(ticket => new TicketVm
            {
                SeatNumber = ticket.SeatNumber
            }).ToList()
        }).ToList();

        return bookingVms;
    }
}

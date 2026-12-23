using ConcertBooking.WebApp.Application.DTOs;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Commands.BookTickets;

public sealed record BookTicketsCommand(
    Guid ConcertId,
    List<string> SelectedSeats)
    : IRequest<Result<BookingDto>>;

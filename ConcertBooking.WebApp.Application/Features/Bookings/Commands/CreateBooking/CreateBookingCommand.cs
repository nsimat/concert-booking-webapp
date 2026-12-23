using ConcertBooking.WebApp.Application.Common;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Enums;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Commands.CreateBooking;

public sealed record CreateBookingCommand(Guid ConcertId, List<string> SelectedSeats) : IRequest<Result<Guid>>;

using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Tickets.Commands;

public sealed record GetMyTicketsCommand() : IRequest<Result<List<BookingVm>>>;

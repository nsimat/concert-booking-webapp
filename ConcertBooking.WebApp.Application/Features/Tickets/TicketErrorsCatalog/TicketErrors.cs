using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Application.Features.Tickets.TicketErrorsCatalog;

public static class TicketErrors
{
    public static Error NotAuthenticated =>
        Error.Unauthorized("Ticket.NotAuthenticated", "You must be signed in to perform this action.");
}

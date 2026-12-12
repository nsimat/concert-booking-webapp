using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Application.Features.Venues.VenueErrorsCatalog;

public static class VenueErrors
{
    public static Error VenueNotFound(Guid venueId) =>
        Error.NotFound("Venue.NotFound", $"Venue with ID '{venueId}' was not found.");

    public static Error NotAuthenticated =>
        Error.Unauthorized("Venue.NotAuthenticated", "You must be signed in to perform this action.");

    public static Error CustomerNotFound =>
        Error.NotFound("Venue.CustomerNotFound", "No customer profile is associated with the current user.");

    public static Error Unauthorized =>
        Error.Unauthorized("Venue.Unauthorized", "You do not have permission to access this resource.");
}

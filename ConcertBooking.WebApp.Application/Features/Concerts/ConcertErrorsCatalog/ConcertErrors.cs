using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;

public static class ConcertErrors
{
    public static Error ConcertNotFound(Guid concerttId) =>
        Error.NotFound("Concert.NotFound", $"Concert with ID '{concerttId}' was not found.");

    public static Error NotAuthenticated =>
        Error.Unauthorized("Concert.NotAuthenticated", "You must be signed in to perform this action.");

    public static Error NotAuthorized =>
        Error.Unauthorized("Concert.NotAuthorized", "You do not have permission to perform this action.");

    public static Error ArtistAlreadyExists(string stageName) =>
        Error.Conflict("Concert.AlreadyExists", $"Artist with stage name '{stageName}' already exists.");
    public static Error VenueDoesNotExist =>
        Error.NotFound("Concert.VenueDoesNotExist", "Venue does not exist.");
    public static Error ArtistDoesNotExist =>
        Error.NotFound("Concert.ArtistDoesNotExist", "Artist does not exist.");

}

using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Application.Features.Artists.ArtistErrorsCatalog;

public static class ArtistErrors
{
    public static Error ArtistNotFound(Guid artistId) =>
        Error.NotFound("Artist.NotFound", $"Artist with ID '{artistId}' was not found.");

    public static Error NotAuthenticated =>
        Error.Unauthorized("Artist.NotAuthenticated", "You must be signed in to perform this action.");

    public static Error NotAuthorized =>
        Error.Unauthorized("Artist.NotAuthorized", "You do not have permission to perform this action.");

    public static Error ArtistAlreadyExists(string stageName) =>
        Error.Conflict("Artist.AlreadyExists", $"Artist with stage name '{stageName}' already exists.");
}

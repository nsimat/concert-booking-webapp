using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Application.Features.Identity.AuthErrorsCatalog;

public static class AuthErrors
{
    public static Error UserNotFound(Guid userId) =>
        Error.NotFound("User.NotFound", $"User with ID '{userId}' was not found.");

    public static Error NotAuthenticated =>
        Error.Unauthorized("User.NotAuthenticated", "You must be signed in to perform this action.");
}

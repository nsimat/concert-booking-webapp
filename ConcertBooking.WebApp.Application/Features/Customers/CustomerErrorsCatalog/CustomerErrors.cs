using ConcertBooking.WebApp.Domain.Common;

namespace ConcertBooking.WebApp.Application.Features.Customers.CustomerErrorsCatalog;

public static class CustomerErrors
{
    public static Error CustomerNotFound(Guid customerId) =>
        Error.NotFound("Customer.NotFound", $"No customer profile was found for the current user '{customerId}'.");

    public static Error NotAuthenticated =>
        Error.Unauthorized("Customer.NotAuthenticated", "User is not authenticated.");
}

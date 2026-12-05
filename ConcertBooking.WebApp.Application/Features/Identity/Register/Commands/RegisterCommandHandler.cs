using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ConcertBooking.WebApp.Application.Features.Identity.Register.Commands;

internal sealed class RegisterCommandHandler(
    IIdentityService identityService,
    ICustomerRepository customerRepository,
    ILogger<RegisterCommandHandler> logger) // , IUnitOfWork unitOfWork
    : IRequestHandler<RegisterCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // 0. Check if the user already exists
        Result<bool> checkingResult = await identityService.CheckUserByEmailAsync(request.Email, cancellationToken);
        if (checkingResult.IsFailure)
        {
            return Error.Conflict("Auth.UserAlreadyExists", "User already exists.");
        }

        // 1. Register the credentials of the new customer (in the Identity base)
        Result<Guid> created = await identityService.RegisterAsync(request.Email, request.Password, cancellationToken);
        if(created.IsFailure)
        {
            return created.Error;
        }

        try
        {
            // 2. Create the new customer
            var customer = new Customer(created.Data, request.FirstName, request.LastName, request.Email,
                request.PhoneNumber);

            // 3. Add the new customer to the repository
            await customerRepository.AddAsync(customer, cancellationToken);

            // 4. Return the ID of the new customer
            return customer.Id;
        }
        catch (Exception ex)
        {
            // 5. Compensation: If the customer creation failed, we cancel the user creation.
            logger.LogError(ex, "Customer creation failed for user {UserId}; rolling back identity user.", created.Data);
            try
            {
                Result rollback = await identityService.DeleteUserAsync(created.Data, CancellationToken.None);
                if (rollback.IsFailure)
                {
                    logger.LogCritical("Rollback failed for user {UserId}: {Error}", created.Data, rollback.Error.Message);
                }
            }
            catch (Exception rollbackEx)
            {
                logger.LogCritical(rollbackEx, "Rollback threw for user {UserId}.", created.Data);
            }
            return Error.Failure("Customer.CreationFailed", "Registration could not be completed.");
        }
    }
}

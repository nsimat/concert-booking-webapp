using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Customers.CustomerErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Customers.Commands.UpdateUserProfile;

internal class UpdateUserProfileCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser)
    : IRequestHandler<UpdateUserProfileCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        Guid? userId = currentUser.UserId;
        if (userId is null || userId != request.UserId)
        {
            return CustomerErrors.NotAuthenticated;
        }

        Customer? customer = await unitOfWork.CustomerRepository.GetByIdAsync(userId.Value, cancellationToken);
        if (customer is null)
        {
            return CustomerErrors.CustomerNotFound(userId.Value);
        }

        customer.UpdateProfile(request.FirstName, request.LastName, request.Email, request.PhoneNumber);
        await unitOfWork.CustomerRepository.UpdateAsync(customer, cancellationToken);
        return Unit.Value;
    }
}

using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Customers.CustomerErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Customers.Queries.GetUserProfile;

public class GetUserProfileQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService) : IRequestHandler<GetUserProfileQuery, Result<UserProfileVm>>
{
    public async Task<Result<UserProfileVm>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        // 0. Get the current user's ID from the ICurrentUserService
        Guid? currentUserId = currentUserService.UserId;
        if (currentUserId is null)
        {
            return CustomerErrors.NotAuthenticated;
        }

        // 1. Retrieve the user profile from the database using the provided userId.
        Customer? userProfile = await unitOfWork.CustomerRepository.GetByIdAsync(currentUserId.Value, cancellationToken);
        if (userProfile is null)
        {
            return CustomerErrors.CustomerNotFound(currentUserId.Value);
        }

        // 2. Map the user profile entity to the UserProfileVm and return the result.
        var userProfileVm = new UserProfileVm
        {
            FirstName = userProfile.FirstName,
            LastName = userProfile.LastName,
            Email = userProfile.Email,
            PhoneNumber = userProfile.PhoneNumber
        };

        return userProfileVm;
    }
}

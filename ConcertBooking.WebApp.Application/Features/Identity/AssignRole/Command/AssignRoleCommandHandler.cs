using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Features.Identity.AuthErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ConcertBooking.WebApp.Application.Features.Identity.AssignRole.Command;

internal class AssignRoleCommandHandler(IIdentityService identityService)
    : IRequestHandler<AssignRoleCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
    {
        Result result = await identityService.AddRoleToUserAsync(
            request.Email,
            request.Role,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return Error.Failure(
                "User.AddToRole",
                $"Failed to assign role '{request.Role}' to user '{request.Email}'.");
        }
        return Unit.Value;
    }

}

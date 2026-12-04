using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Identity.Revoke.Commands;

public class LogoutCommandHandler(IIdentityService identityService) : IRequestHandler<LogoutCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        // Call the LogoutAsync method of the IIdentityService to log out the user
        await identityService.LogoutAsync();
        // Return a successful result with no value
        return Unit.Value;
    }
}
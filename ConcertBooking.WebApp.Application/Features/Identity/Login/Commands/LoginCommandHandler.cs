using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Identity.Login.Commands;

internal sealed class LoginCommandHandler(
    IIdentityService identityService) 
    : IRequestHandler<LoginCommand, Result<AccessTokenResponse>>
{
    public async Task<Result<AccessTokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken) => await identityService.LoginAsync(request.Email, request.Password, cancellationToken);
}
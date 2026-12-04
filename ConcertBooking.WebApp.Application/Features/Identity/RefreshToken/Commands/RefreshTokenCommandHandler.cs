using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Identity.RefreshToken.Commands;

internal sealed class RefreshTokenCommandHandler(
    IIdentityService identityService) : IRequestHandler<RefreshTokenCommand, Result<AccessTokenResponse>>
{
    public async Task<Result<AccessTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken) => await identityService.RefreshAsync(request.RefreshToken, cancellationToken);
}
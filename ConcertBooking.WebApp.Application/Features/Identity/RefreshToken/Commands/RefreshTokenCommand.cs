using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Identity.RefreshToken.Commands;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<Result<AccessTokenResponse>>;
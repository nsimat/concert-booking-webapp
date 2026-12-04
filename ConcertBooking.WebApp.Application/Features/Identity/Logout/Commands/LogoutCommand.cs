using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Identity.Revoke.Commands;

public sealed record LogoutCommand() : IRequest<Result<Unit>>;
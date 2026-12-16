using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Identity.AssignRole.Command;

public sealed record AssignRoleCommand(string Email, string Role) : IRequest<Result<Unit>>;

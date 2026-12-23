using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Customers.Queries.GetUserProfile;

public sealed record GetUserProfileQuery() : IRequest<Result<UserProfileVm>>;

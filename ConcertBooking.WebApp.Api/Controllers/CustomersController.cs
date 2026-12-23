using ConcertBooking.WebApp.Api.DTOs.Customers;
using ConcertBooking.WebApp.Api.Utilities;
using ConcertBooking.WebApp.Application.Features.Customers.Commands.UpdateUserProfile;
using ConcertBooking.WebApp.Application.Features.Customers.Queries.GetUserProfile;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[Authorize(Roles = "Customer")]
[ApiController]
[Route("api/[controller]")]
public class CustomersController(IMediator mediator) : ControllerBase
{
    // GET
    [HttpGet("profile")]
    [Tags("Customers")]
    [EndpointSummary("Retrieves the profile information of the currently authenticated customer.")]
    [EndpointDescription("Fetches the profile details of the currently authenticated customer, including first name, last name, email, and phone number.")]
    [EndpointName("Get Customer Profile")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserProfileVm))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetUserProfile(CancellationToken cancellationToken)
    {
        var query = new GetUserProfileQuery();
        Result<UserProfileVm> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [HttpPut("update-profile")]
    [Tags("Customers")]
    [EndpointSummary("Updates the profile information of the currently authenticated customer.")]
    [EndpointDescription("Updates the profile details of the currently authenticated customer, including first name, last name, email, and phone number.")]
    [EndpointName("Update Customer Profile")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> UpdateUserProfile(Guid userId, UpdateUserProfileRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateUserProfileCommand(
            userId,
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber ?? "");

        Result<Unit> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }
}

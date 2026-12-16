using ConcertBooking.WebApp.Api.Utilities;
using ConcertBooking.WebApp.Application.Features.Tickets.Commands;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController(IMediator mediator) : ControllerBase
{
    [Authorize(Roles = "Customer")]
    [HttpGet("mytickets")]
    [Tags("Tickets")]
    [EndpointSummary("Gets the tickets booked by a customer.")]
    [EndpointDescription("Retrieves the list of tickets booked by a customer using their unique identifier.")]
    [EndpointName("Get My Tickets")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<BookingVm>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> MyTickets(CancellationToken cancellationToken)
    {
        var command = new GetMyTicketsCommand();
        Result<List<BookingVm>> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, Ok);
    }
}

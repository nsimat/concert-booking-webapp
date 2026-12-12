using ConcertBooking.WebApp.Api.Contracts.Venues;
using ConcertBooking.WebApp.Api.Utilities;
using ConcertBooking.WebApp.Application.Features.Venues.Commands.CreateVenue;
using ConcertBooking.WebApp.Application.Features.Venues.Commands.DeleteVenue;
using ConcertBooking.WebApp.Application.Features.Venues.Commands.UpdateVenue;
using ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenueDetails;
using ConcertBooking.WebApp.Application.Features.Venues.Queries.GetVenuesList;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VenuesController(IMediator mediator) : ControllerBase
{
    // methods to handle HTTP requests
    [Authorize(Roles = "Customer, Admin")]
    [HttpGet("all")]
    [Tags("Venues")]
    [EndpointSummary("Get all venues")]
    [EndpointDescription("Retrieves a list of all venues.")]
    [EndpointName("Get All Venues")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<VenueListVm>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetAllVenues()
    {
        var query = new GetVenuesListQuery();
        Result<List<VenueListVm>> result = await mediator.Send(query);
        return this.FromResult(result, Ok);
    }

    [Authorize(Roles = "Customer, Admin")]
    [HttpGet("{venueId:guid}")]
    [Tags("Venues")]
    [EndpointSummary("Get a venue by ID")]
    [EndpointDescription("Retrieves detailed information about a specific venue by its unique identifier.")]
    [EndpointName("Get Venue by ID")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(VenueDetailVm))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetVenueById(
        Guid venueId,
        CancellationToken cancellationToken)
    {
        var query = new GetVenueDetailQuery(venueId);
        Result<VenueDetailVm> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{venueId:guid}")]
    [Tags("Venues")]
    [EndpointSummary("Update a venue")]
    [EndpointDescription("Updates the details of an existing venue.")]
    [EndpointName("Update Venue")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> UpdateVenue(Guid venueId, [FromBody] VenueRequest venueRequest, CancellationToken cancellationToken)
    {
        var command = new UpdateVenueCommand(venueId, venueRequest.Name, venueRequest.Address, venueRequest.SeatCapacity);
        Result<Unit> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Tags("Venues")]
    [EndpointSummary("Create a new venue")]
    [EndpointDescription("Creates a new venue with the provided details.")]
    [EndpointName("Create Venue")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreateVenue(
        [FromBody] CreateVenueRequest createVenueRequest,
        CancellationToken cancellationToken)
    {
        var command = new CreateVenueCommand(
            createVenueRequest.Name,
            createVenueRequest.Address,
            createVenueRequest.SeatCapacity);
        Result<Guid> result = await mediator.Send(command, cancellationToken);

        return this.FromResult(result, venueId => CreatedAtAction(nameof(GetVenueById), new { venueId }, new { venueId }));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{venueId:guid}")]
    [Tags("Venues")]
    [EndpointSummary("Delete a venue")]
    [EndpointDescription("Deletes an existing venue by its unique identifier.")]
    [EndpointName("Delete Venue")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> DeleteVenue(Guid venueId, CancellationToken cancellationToken)
    {
        var command = new DeleteVenueCommand(venueId);
        Result<Unit> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }
}

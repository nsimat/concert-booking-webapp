using ConcertBooking.WebApp.Api.DTOs.Concerts;
using ConcertBooking.WebApp.Api.Utilities;
using ConcertBooking.WebApp.Application.Features.Bookings.Queries.GetTicketsForConcert;
using ConcertBooking.WebApp.Application.Features.Concerts.Commands.CreateConcert;
using ConcertBooking.WebApp.Application.Features.Concerts.Commands.DeleteConcert;
using ConcertBooking.WebApp.Application.Features.Concerts.Commands.UpdateConcert;
using ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertDetails;
using ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertsList;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[Authorize(Roles = "Admin,Manager")]
[ApiController]
[Route("api/[controller]")]
public class ConcertsController(IMediator mediator) : ControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> GetAllConcerts(CancellationToken cancellationToken)
    {
        var query = new GetConcertsListQuery();
        Result<List<ConcertListVm>> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [HttpGet("{concertId:guid}")]
    [Tags("Concerts")]
    [EndpointSummary("Gets a concert by ID.")]
    [EndpointDescription("Retrieves the details of a concert by its unique identifier.")]
    [EndpointName("Get Concert By ID")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ConcertDetailsVm))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> EditConcert(
        Guid concertId,
        CancellationToken cancellationToken)
    {
        var query = new GetConcertDetailsQuery(concertId);
        Result<ConcertDetailsVm> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [HttpPost("")]
    [Tags("Concerts")]
    [EndpointSummary("Creates a new concert.")]
    [EndpointDescription("Creates a new concert with the provided details.")]
    [EndpointName("Create Concert")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Guid))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreateConcert(
        [FromBody] CreateConcertRequest request,
        IFormFile? image,
        CancellationToken cancellationToken)
    {
        await using Stream? imageStream = image?.OpenReadStream();
        var command = new CreateConcertCommand(
            request.Title,
            request.Description,
            imageStream,
            image?.FileName,
            request.Status,
            request.ConcertDate,
            request.VenueId,
            request.ArtistId);

        Result<Guid> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, concertId => CreatedAtAction(nameof(EditConcert), new { concertId }, new { concertId }));
    }

    [HttpPut("{concertId:guid}")]
    [Tags("Concerts")]
    [EndpointSummary("Updates an existing concert.")]
    [EndpointDescription("Updates the details of an existing concert with the provided information.")]
    [EndpointName("Update Concert")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> UpdateConcert(
        Guid concertId,
        [FromBody] UpdateConcertRequest request,
        IFormFile? image,
        CancellationToken cancellationToken)
    {
        await using Stream? imageStream = image?.OpenReadStream();
        var command = new UpdateConcertCommand(
            concertId,
            request.Title,
            request.Description,
            imageStream,
            request.ImageUrl,
            request.Status,
            request.ConcertDate,
            request.VenueId,
            request.ArtistId);

        Result<Unit> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }

    [HttpDelete("{concertId:guid}")]
    [Tags("Concerts")]
    [EndpointSummary("Deletes a concert by ID.")]
    [EndpointDescription("Deletes a concert with the specified unique identifier.")]
    [EndpointName("Delete Concert")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> DeleteConcert(Guid concertId, CancellationToken cancellationToken)
    {
        var command = new DeleteConcertCommand(concertId);
        Result<Unit> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }

    [HttpGet("{concertId:guid}/tickets")]
    [Tags("Concerts")]
    [EndpointSummary("Gets tickets for a specific concert.")]
    [EndpointDescription("Retrieves a list of tickets available for the specified concert.")]
    [EndpointName("Get Tickets For Concert")]
    public async Task<IActionResult> GetTicketsForConcert(Guid concertId, CancellationToken cancellationToken)
    {
        var query = new GetTicketsForConcertQuery(concertId);
        Result<List<DashboardVm>> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }
}

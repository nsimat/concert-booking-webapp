using ConcertBooking.WebApp.Api.Contracts.Bookings;
using ConcertBooking.WebApp.Api.Utilities;
using ConcertBooking.WebApp.Application.DTOs;
using ConcertBooking.WebApp.Application.Features.Bookings.Commands.BookTickets;
using ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetAvailableTicketsForConcert;
using ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertDetails;
using ConcertBooking.WebApp.Application.Features.Tickets.Commands;
using ConcertBooking.WebApp.Application.Features.Welcome.Queries.GetHomeConcertsList;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController(IMediator mediator) : ControllerBase
{
    [HttpGet("concerts")]
    [Tags("Home")]
    [EndpointSummary("Gets the list of concerts for the home page.")]
    [EndpointDescription("Retrieves the list of concerts to be displayed on the home page.")]
    [EndpointName("Get Home Concerts")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<HomeConcertVm>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetHomeConcertsListAsync(CancellationToken cancellationToken)
    {
        var query = new HomeConcertsQuery();
        Result<List<HomeConcertVm>> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [HttpGet("concerts/{concertId}")]
    [Tags("Home")]
    [EndpointSummary("Gets the details of a specific concert for the home page.")]
    [EndpointDescription("Retrieves the details of a specific concert to be displayed on the home page.")]
    [EndpointName("Get Home Concert Details")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ConcertDetailsVm))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> HomeConcertDetails(Guid concertId, CancellationToken cancellationToken)
    {
        var query = new GetConcertDetailsQuery(concertId);
        Result<ConcertDetailsVm> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [Authorize(Roles = "Customer")]
    [HttpGet("concerts/{concertId}/tickets")]
    [Tags("Home")]
    [EndpointSummary("Gets the available tickets for a specific concert.")]
    [EndpointDescription("Retrieves the list of available tickets for a specific concert.")]
    [EndpointName("Get Available Tickets For Concert")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<AvailableTicketVm>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetAvailableTicketsForConcertAsync(Guid concertId, CancellationToken cancellationToken)
    {
        var query = new GetAvailableTicketsForConcertQuery(concertId);
        Result<AvailableTicketVm> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [Authorize(Roles = "Customer")]
    [HttpPost("concerts/{concertId}/tickets")]
    [Tags("Home")]
    [EndpointSummary("Books tickets for a specific concert.")]
    [EndpointDescription("Books the selected tickets for a specific concert.")]
    [EndpointName("Book Tickets For Concert")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BookingDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> BookTicketsAsync([FromBody] BookTicketsRequest request, CancellationToken cancellationToken)
    {
        var command = new BookTicketsCommand(request.ConcertId, request.SelectedSeats);
        Result<BookingDto> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, Ok);
    }

}

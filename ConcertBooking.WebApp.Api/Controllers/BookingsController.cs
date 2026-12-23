using ConcertBooking.WebApp.Api.DTOs.Bookings;
using ConcertBooking.WebApp.Api.Utilities;
using ConcertBooking.WebApp.Application.Features.Bookings.Commands.CancelBooking;
using ConcertBooking.WebApp.Application.Features.Bookings.Commands.CreateBooking;
using ConcertBooking.WebApp.Application.Features.Bookings.Commands.DeleteBooking;
using ConcertBooking.WebApp.Application.Features.Bookings.Commands.UpdateBooking;
using ConcertBooking.WebApp.Application.Features.Bookings.Queries.GetBookingDetails;
using ConcertBooking.WebApp.Application.Features.Bookings.Queries.GetBookingsList;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookingsController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Retrieves all bookings for the authenticated customer.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
    /// <returns>The list of bookings.</returns>
    [Authorize(Roles = "Customer")]
    [HttpGet("all")]
    [Tags("Bookings")]
    [EndpointSummary("Gets all bookings.")]
    [EndpointDescription("Retrieves a list of all bookings.")]
    [EndpointName("Get All Bookings")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<BookingListVm>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetAllBookings(CancellationToken cancellationToken)
    {
        var getBookingsListQuery = new GetBookingsListQuery();
        Result<List<BookingListVm>> result = await mediator.Send(getBookingsListQuery, cancellationToken);
        return this.FromResult(result, Ok);
    }

    /// <summary>
    /// Retrieves the details of a booking by its unique identifier.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking to retrieve.</param>
    /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
    /// <returns>The booking details when found.</returns>
    [Authorize(Roles = "Customer")]
    [HttpGet("{bookingId:guid}")]
    [Tags("Bookings")]
    [EndpointSummary("Gets a booking by ID.")]
    [EndpointDescription("Retrieves the details of a booking by its ID.")]
    [EndpointName("Get Booking By ID")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BookingDetailVm))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetBookingById(
        Guid bookingId,
        CancellationToken cancellationToken)
    {
        Result<BookingDetailVm> result = await mediator.Send(new GetBookingDetailQuery { Id = bookingId }, cancellationToken);
        return this.FromResult(result, Ok);
    }

    /// <summary>
    /// Creates a new booking for the authenticated customer using the provided booking details.
    /// </summary>
    /// <param name="request">The booking creation request containing the concert identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
    /// <returns>The created booking identifier when successful.</returns>
    [Authorize(Roles = "Customer")]
    [HttpPost]
    [Tags("Bookings")]
    [EndpointSummary("Creates a new booking.")]
    [EndpointDescription("Creates a new booking with the provided details.")]
    [EndpointName("Create Booking")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CreateBookingResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreateBooking(
        [FromBody] CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateBookingCommand(request.ConcertId, request.SeatNumbers);
        Result<Guid> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, bookingId => CreatedAtAction(nameof(GetBookingById), new { bookingId }, new CreateBookingResponse(bookingId)));
    }

    /// <summary>
    /// Updates an existing booking with the provided details.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking to update.</param>
    /// <param name="request">The updated booking details.</param>
    /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
    /// <returns>A result indicating the outcome of the update operation.</returns>
    [Authorize(Roles = "Admin,Customer")]
    [HttpPut("{bookingId:guid}")]
    [Tags("Bookings")]
    [EndpointSummary("Updates an existing booking.")]
    [EndpointDescription("Updates an existing booking with the provided details.")]
    [EndpointName("Update Booking")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> UpdateBooking(
        Guid bookingId,
        [FromBody] UpdateBookingRequest request,
        CancellationToken cancellationToken)
    {
        UpdateBookingCommand command = request.ToCommand(bookingId);
        Result<Unit> result = await mediator.Send(command, cancellationToken);

        return this.FromResult(result, _ => NoContent());
    }

    /// <summary>
    /// Deletes an existing booking with the provided ID.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking to delete.</param>
    /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
    /// <returns>A result indicating the outcome of the delete operation.</returns>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{bookingId:guid}")]
    [Tags("Bookings")]
    [EndpointSummary("Deletes an existing booking.")]
    [EndpointDescription("Deletes an existing booking with the provided ID.")]
    [EndpointName("Delete Booking")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> DeleteBooking(
        Guid bookingId,
        CancellationToken cancellationToken)
    {
        Result<Unit> result = await mediator.Send(new DeleteBookingCommand { Id = bookingId }, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }

    /// <summary>
    /// Cancels an existing booking by its identifier.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking to cancel.</param>
    /// <param name="cancellationToken">A token used to cancel the asynchronous operation.</param>
    /// <returns>A response indicating the result of the cancellation operation.</returns>
    [Authorize(Roles = "Admin,Customer")]
    [HttpPost("{bookingId:guid}/cancel")]
    [Tags("Bookings")]
    [EndpointSummary("Cancels an existing booking.")]
    [EndpointDescription("Cancels an existing booking with the provided ID.")]
    [EndpointName("Cancel Booking")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CancelBooking(
        Guid bookingId,
        CancellationToken cancellationToken)
    {
        Result<Unit> result = await mediator.Send(new CancelBookingCommand (bookingId ), cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }

    [HttpPost("{id}/pay")] // This results in /api/bookings/{id}/pay
    public IActionResult Pay(Guid id)
    {
        // If your logic specifically returns NotFound() here,
        // verify that the ID exists in your database.
        return Ok();
    }


}

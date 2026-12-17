using ConcertBooking.WebApp.Api.DTOs.Artists;
using ConcertBooking.WebApp.Api.Utilities;
using ConcertBooking.WebApp.Application.Features.Artists.Commands.CreateArtist;
using ConcertBooking.WebApp.Application.Features.Artists.Commands.DeleteArtist;
using ConcertBooking.WebApp.Application.Features.Artists.Commands.UpdateArtist;
using ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistDetails;
using ConcertBooking.WebApp.Application.Features.Artists.Queries.GetArtistsList;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[Authorize(Roles = "Admin,Manager")]
[ApiController]
[Route("api/[controller]")]
public class ArtistsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{artistId:guid}")]
    [Tags("Artists")]
    [EndpointSummary("Gets an artist by ID.")]
    [EndpointDescription("Retrieves the details of an artist by their unique identifier.")]
    [EndpointName("Get Artist By ID")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ArtistDetailsVm))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetArtistById(Guid artistId, CancellationToken cancellationToken)
    {
        var query = new GetArtistDetailsQuery(artistId);
        Result<ArtistDetailsVm> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [HttpGet("all")]
    [Tags("Artists")]
    [EndpointSummary("Gets all artists.")]
    [EndpointDescription("Retrieves the list of all artists.")]
    [EndpointName("Get All Artists")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ArtistListVm>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetAllArtists(CancellationToken cancellationToken)
    {
        var query = new GetArtistListQuery();
        Result<List<ArtistListVm>> result = await mediator.Send(query, cancellationToken);
        return this.FromResult(result, Ok);
    }

    [HttpPost]
    [Tags("Artists")]
    [EndpointSummary("Creates a new artist.")]
    [EndpointDescription("Creates a new artist with the provided details.")]
    [EndpointName("Create Artist")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Guid))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreateArtist(
        [FromBody] CreateArtistRequest request,
        IFormFile? image,
        CancellationToken cancellationToken)
    {
        await using Stream? imageStream = image?.OpenReadStream();
        var command = new CreateArtistCommand(
            request.StageName,
            request.Bio,
            request.MusicalStyle,
            imageStream,
            request.ImageUrl);
        Result<Guid> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, artistId => CreatedAtAction(nameof(GetArtistById), new { artistId }, new { artistId }));
    }

    [HttpPut("{artistId:guid}")]
    [Tags("Artists")]
    [EndpointSummary("Updates an existing artist.")]
    [EndpointDescription("Updates the details of an existing artist.")]
    [EndpointName("Update Artist")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> UpdateArtist(
        [FromRoute] Guid artistId,
        [FromBody] UpdateArtistRequest request,
        IFormFile? image,
        CancellationToken cancellationToken)
    {
        await using Stream? imageStream = image?.OpenReadStream();
        var command = new UpdateArtistCommand(
            artistId,
            request.StageName,
            request.Bio,
            request.MusicalStyle,
            imageStream,
            request.ImageUrl);
        Result<Unit> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }

    [HttpDelete("{artistId:guid}")]
    [Tags("Artists")]
    [EndpointSummary("Deletes an existing artist.")]
    [EndpointDescription("Deletes an existing artist by its ID.")]
    [EndpointName("Delete Artist")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> DeleteArtist(
        [FromRoute] Guid artistId,
        IFormFile? image,
        CancellationToken cancellationToken)
    {
        await using Stream? imageStream = image?.OpenReadStream();
        var command = new DeleteArtistCommand(artistId, imageStream);
        Result<Unit> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }
}

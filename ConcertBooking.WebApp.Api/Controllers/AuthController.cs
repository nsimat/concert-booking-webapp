using ConcertBooking.WebApp.Api.DTOs.Identity;
using ConcertBooking.WebApp.Api.Utilities;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Features.Identity.AssignRole.Command;
using ConcertBooking.WebApp.Application.Features.Identity.Login.Commands;
using ConcertBooking.WebApp.Application.Features.Identity.RefreshToken.Commands;
using ConcertBooking.WebApp.Application.Features.Identity.Register.Commands;
using ConcertBooking.WebApp.Application.Features.Identity.Revoke.Commands;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Registers a new user account using the supplied identity details.
    /// </summary>
    /// <param name="request">The registration request containing the email, password, name, and optional phone number.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the registration operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an OK response with the registered user's identifier.</returns>
    [HttpPost("register")]
    [Tags("Authentication")]
    [EndpointSummary("Registers a new user account.")]
    [EndpointDescription("Creates a new user account with the provided email, password, name, and optional phone number.")]
    [EndpointName("Register User")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Guid))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> RegisterAsync(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            request.PhoneNumber);

        Result<Guid> result = await mediator.Send(command, cancellationToken);
        return Ok(result.Data);
    }

    /// <summary>
    /// Authenticates a user using the supplied login credentials.
    /// </summary>
    /// <param name="request">The login request containing the user's email address and password.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the login operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an OK response with the generated access token.</returns>
    [HttpPost("login")]
    [Tags("Authentication")]
    [EndpointSummary("Logs in a user.")]
    [EndpointDescription("Authenticates a user with the provided email and password.")]
    [EndpointName("Login User")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AccessTokenResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> LoginAsync(
        [FromBody] LoginUserRequest request,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            request.Email,
            request.Password);

        Result<AccessTokenResponse> result = await mediator.Send(command, cancellationToken);
        return Ok(result.Data);
    }

    /// <summary>
    /// Refreshes an access token using the provided refresh token.
    /// </summary>
    /// <param name="refreshToken">The refresh token used to generate a new access token.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the refresh token operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an OK response with the generated access token.</returns>
    [HttpPost("refresh-token")]
    [Tags("Authentication")]
    [EndpointSummary("Refreshes an access token.")]
    [EndpointDescription("Generates a new access token using the provided refresh token.")]
    [EndpointName("Refresh Token")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AccessTokenResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> RefreshTokenAsync(
        [FromBody] string refreshToken,
        CancellationToken cancellationToken)
    {
        var command = new RefreshTokenCommand(refreshToken);
        Result<AccessTokenResponse> result = await mediator.Send(command, cancellationToken);
        return Ok(result.Data);
    }

    /// <summary>
    /// Logs out the currently authenticated user.
    /// </summary>
    /// <param name="cancellationToken">A token that can be used to cancel the logout operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a NoContent response.</returns>
    [HttpPost("logout")]
    [Tags("Authentication")]
    [EndpointSummary("Logs out a user.")]
    [EndpointDescription("Logs out the currently authenticated user.")]
    [EndpointName("Logout User")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken)
    {
        var command = new LogoutCommand();
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpPost("assign-role")]
    [Tags("Authentication")]
    [EndpointSummary("Assigns a role to a user.")]
    [EndpointDescription("Assigns a specified role to a user.")]
    [EndpointName("Assign Role to User")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> AssignRoleAsync([FromBody] AssignRoleRequest assignRoleRequest, CancellationToken cancellationToken)
    {
        var command = new AssignRoleCommand(assignRoleRequest.Email, assignRoleRequest.Role);
        Result<Unit> result = await mediator.Send(command, cancellationToken);
        return this.FromResult(result, _ => NoContent());
    }
}

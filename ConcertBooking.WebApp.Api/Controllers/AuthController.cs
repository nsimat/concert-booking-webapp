using ConcertBooking.WebApp.Api.Contracts.Identity;
using ConcertBooking.WebApp.Application.Features.Identity.Login.Commands;
using ConcertBooking.WebApp.Application.Features.Identity.RefreshToken.Commands;
using ConcertBooking.WebApp.Application.Features.Identity.Register.Commands;
using ConcertBooking.WebApp.Application.Features.Identity.Revoke.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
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
        
        var result = await mediator.Send(command, cancellationToken);
        return Ok(result.Data);
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(
        [FromBody] LoginUserRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            request.Email,
            request.Password);

        var result = await mediator.Send(command, cancellationToken);
        return Ok(result.Data);
    }
    
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshTokenAsync(
        [FromBody] string refreshToken, 
        CancellationToken cancellationToken)
    {
        var command = new RefreshTokenCommand(refreshToken);
        var result = await mediator.Send(command, cancellationToken);
        return Ok(result.Data);
    }
    
    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken)
    {
        var command = new LogoutCommand();
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }
    
}
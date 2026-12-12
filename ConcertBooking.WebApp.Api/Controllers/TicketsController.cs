using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    // GET
    public IActionResult Index()
    {
        return Ok("TicketsController is working!");
    }
}

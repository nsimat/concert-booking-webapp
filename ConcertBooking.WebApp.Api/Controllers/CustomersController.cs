using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.WebApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    // GET
    public IActionResult Index()
    {
        return Ok("CustomersController is working!");
    }
}

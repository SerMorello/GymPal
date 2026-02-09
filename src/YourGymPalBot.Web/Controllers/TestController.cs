using Microsoft.AspNetCore.Mvc;

namespace YourGymPalBot.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            Status = "Running",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0"
        });
    }
}

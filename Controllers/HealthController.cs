using Microsoft.AspNetCore.Mvc;

namespace NewDotNetRandomProject.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            checkedAtUtc = DateTime.UtcNow
        });
    }
}

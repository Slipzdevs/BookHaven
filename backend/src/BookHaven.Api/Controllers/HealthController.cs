using Microsoft.AspNetCore.Mvc;

namespace BookHaven.Api.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "ok", service = "BookHaven.Api" });
    }
}

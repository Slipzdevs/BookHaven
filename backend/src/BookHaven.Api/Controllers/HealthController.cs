using BookHaven.Api.Data;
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

    [HttpGet("db")]
    public async Task<IActionResult> GetDatabase(
        [FromServices] AppDbContext database,
        CancellationToken cancellationToken)
    {
        var canConnect = await database.Database.CanConnectAsync(cancellationToken);

        return canConnect
            ? Ok(new { database = "ok" })
            : StatusCode(StatusCodes.Status503ServiceUnavailable, new { database = "unavailable" });
    }
}

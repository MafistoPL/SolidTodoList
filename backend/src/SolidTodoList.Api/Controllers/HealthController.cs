using Microsoft.AspNetCore.Mvc;

namespace SolidTodoList.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController: ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Check()
    {
        return Ok();
    }
}
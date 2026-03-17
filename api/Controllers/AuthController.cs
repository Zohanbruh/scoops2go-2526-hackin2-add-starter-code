using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

/// <summary>
/// Authentication is now handled by a separate Auth Server.
/// This API acts as a Resource Server and only validates JWT tokens issued by the Auth Server.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetAuthStatus()
    {
        return Ok(new { message = "This API is a Resource Server. Authentication is handled by a separate Auth Server." });
    }
}


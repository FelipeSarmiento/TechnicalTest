using Microsoft.AspNetCore.Mvc;

namespace TechnicalTest_Backend.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    
    [HttpPost("login")]
    public IActionResult Login()
    {
        return Ok();
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalTest_Backend.Application.Contracts.Services;
using TechnicalTest_Backend.Domain.Models.Auth;

namespace TechnicalTest_Backend.Controllers;

[AllowAnonymous]
[Route("/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    
    [HttpPost("login")]
    public IActionResult Login([FromBody] User user)
    {
        try
        {
            var result = _authService.Login(user.Username, user.Password);
            return Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using RMS.Application.DTOs.Auth;
using RMS.Application.Interfaces.Services;

namespace RMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var result = await _authService.RegisterAsync(request);

            return StatusCode(StatusCodes.Status201Created,result);
        }
        catch (InvalidOperationException)
        {
            return Conflict(new
            {
                Message = "Registration could not be completed."
            });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if (result == null)
        {
            return Unauthorized(new
            {
                Message = "Invalid credentials."
            });
        }

        return Ok(result);
    }
}
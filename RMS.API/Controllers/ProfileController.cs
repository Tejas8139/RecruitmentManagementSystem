using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    [HttpGet("me")]
    public IActionResult GetProfile()
    {
        var userId = User.FindFirstValue("sub");

        var roles = User.FindAll(ClaimTypes.Role)
            .Select(x => x.Value)
            .ToArray();

        return Ok(new
        {
            UserId = userId,
            Roles = roles
        });
    }
}
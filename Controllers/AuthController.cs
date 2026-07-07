using Microsoft.AspNetCore.Mvc;
using NewDotNetRandomProject.Models;
using NewDotNetRandomProject.Services;

namespace NewDotNetRandomProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        return Ok(await authService.LoginAsync(request));
    }
}

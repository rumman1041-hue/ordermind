using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Dtos.Auth;
using OrderMind.Core.Interfaces;

namespace OrderMind.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    /// <summary>Creates a new business and its Owner account, and logs the owner in.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Register(RegisterRequest request) => Ok(await _auth.RegisterAsync(request));

    /// <summary>Returns a JWT. Send it on every other request as "Authorization: Bearer &lt;token&gt;".</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login(LoginRequest request) => Ok(await _auth.LoginAsync(request));

    /// <summary>The currently logged-in user.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me() => Ok(await _auth.GetMeAsync(User.GetUserId()));
}

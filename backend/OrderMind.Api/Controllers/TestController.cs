using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Interfaces;

namespace OrderMind.Api.Controllers;

/// <summary>Smoke tests for the JWT setup. The Sprint 1 dev-token endpoint is gone: use POST /api/auth/login.</summary>
[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    /// <summary>Open endpoint: no token needed.</summary>
    [HttpGet("ping")]
    public IActionResult Ping() => Ok(new { status = "ok", time = DateTime.UtcNow });

    /// <summary>401 without a token, 200 with a valid one.</summary>
    [Authorize]
    [HttpGet("secure")]
    public IActionResult Secure() => Ok(new
    {
        message = "You are logged in",
        userId = User.FindFirstValue(ClaimTypes.NameIdentifier),
        name = User.FindFirstValue(ClaimTypes.Name),
        email = User.FindFirstValue(ClaimTypes.Email),
        role = User.FindFirstValue(ClaimTypes.Role),
        businessId = User.FindFirstValue(CustomClaimTypes.BusinessId)
    });

    /// <summary>403 for Staff, 200 for Owner.</summary>
    [Authorize(Roles = "Owner")]
    [HttpGet("owner-only")]
    public IActionResult OwnerOnly() => Ok(new { message = "Hello Owner" });
}

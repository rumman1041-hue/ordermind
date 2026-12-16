using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderMind.Core.Dtos;
using OrderMind.Core.Dtos.Auth;
using OrderMind.Core.Dtos.Users;
using OrderMind.Core.Interfaces;

namespace OrderMind.Api.Controllers;

/// <summary>Staff management. Owner only.</summary>
[ApiController]
[Route("api/users")]
[Authorize(Roles = "Owner")]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List() => Ok(await _users.ListAsync(User.GetBusinessId()));

    /// <summary>Adds a Staff account to the owner's business.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateStaffRequest request)
    {
        var created = await _users.CreateStaffAsync(User.GetBusinessId(), request);
        return Created($"/api/users/{created.Id}", created);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _users.DeleteAsync(User.GetBusinessId(), User.GetUserId(), id);
        return NoContent();
    }
}

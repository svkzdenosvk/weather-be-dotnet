using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeatherApi.Dtos;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route("users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly UsersService _usersService;

    public UsersController(UsersService usersService) => _usersService = usersService;

    private string CurrentUserId => User.FindFirst("id")!.Value;
    private string CurrentUserRole => User.FindFirst("role")!.Value;

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var user = await _usersService.FindById(CurrentUserId);
        if (user == null) return NotFound();
        return Ok(new { user.Id, user.Username, role = user.Role.ToString() });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> FindById(string id)
    {
        var user = await _usersService.FindById(id);
        if (user == null) return NotFound();
        return Ok(new { user.Id, user.Username, role = user.Role.ToString() });
    }

    [HttpPatch("me")]
    public async Task<IActionResult> UpdateMe(UpdateUserDto dto)
    {
        try
        {
            var user = await _usersService.Update(CurrentUserId, dto);
            return Ok(new { user.Id, user.Username, role = user.Role.ToString() });
        }
        catch (UnauthorizedAccessException ex) { return Unauthorized(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(string id, UpdateUserDto dto)
    {
        if (CurrentUserRole != "ADMIN" && CurrentUserId != id)
            return Forbid();

        try
        {
            var user = await _usersService.Update(id, dto);
            return Ok(new { user.Id, user.Username, role = user.Role.ToString() });
        }
        catch (UnauthorizedAccessException ex) { return Unauthorized(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeatherApi.Dtos;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route("admin")]
[Authorize(Roles = "ADMIN")]
public class AdminController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminController(AdminService adminService) => _adminService = adminService;

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _adminService.GetAllUsers();
        return Ok(users.Select(u => new { u.Id, u.Username, role = u.Role.ToString() }));
    }

    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(string id)
    {
        try
        {
            await _adminService.DeleteUser(id);
            return Ok(new { success = true });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "User not found" });
        }
    }

    [HttpPatch("users/{id}/role")]
    public async Task<IActionResult> UpdateRole(string id, UpdateRoleDto dto)
    {
        try
        {
            var user = await _adminService.UpdateRole(id, dto.Role);
            return Ok(new { user.Id, user.Username, role = user.Role.ToString() });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "User not found" });
        }
    }
}
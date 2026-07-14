using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeatherApi.Dtos;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route("favourites")]
[Authorize]
public class FavouritesController : ControllerBase
{
    private readonly FavouritesService _favouritesService;

    public FavouritesController(FavouritesService favouritesService) => _favouritesService = favouritesService;

    private string CurrentUserId => User.FindFirst("id")!.Value;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var favourites = await _favouritesService.GetAll(CurrentUserId);
        return Ok(favourites);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddFavouriteDto dto)
    {
        var favourite = await _favouritesService.Add(CurrentUserId, dto);
        return StatusCode(201, favourite);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(string id)
    {
        try
        {
            await _favouritesService.Remove(CurrentUserId, id);
            return Ok(new { success = true });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Favourite not found" });
        }
    }
}
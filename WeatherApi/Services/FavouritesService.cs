using Microsoft.EntityFrameworkCore;
using WeatherApi.Dtos;
using WeatherApi.Models;

namespace WeatherApi.Services;

public class FavouritesService
{
    private readonly ApplicationDbContext _db;

    public FavouritesService(ApplicationDbContext db) => _db = db;

    public async Task<List<Favourite>> GetAll(string userId)
        => await _db.Favourites.Where(f => f.UserId == userId).ToListAsync();

    public async Task<Favourite> Add(string userId, AddFavouriteDto dto)
    {
        var favourite = new Favourite
        {
            Id = Guid.NewGuid().ToString(),
            Name = dto.Name,
            Country = dto.Country,
            Lat = dto.Lat,
            Lon = dto.Lon,
            UserId = userId,
        };

        _db.Favourites.Add(favourite);
        await _db.SaveChangesAsync();
        return favourite;
    }

    public async Task Remove(string userId, string id)
    {
        var favourite = await _db.Favourites.FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);
        if (favourite == null) throw new KeyNotFoundException("Favourite not found");

        _db.Favourites.Remove(favourite);
        await _db.SaveChangesAsync();
    }
}
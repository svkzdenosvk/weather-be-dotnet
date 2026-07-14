using Microsoft.EntityFrameworkCore;
using WeatherApi.Dtos;
using WeatherApi.Models;

namespace WeatherApi.Services;

public class UsersService
{
    private readonly ApplicationDbContext _db;

    public UsersService(ApplicationDbContext db) => _db = db;

    public async Task<User?> FindById(string id)
        => await _db.Users.FindAsync(id);

    public async Task<User> Update(string id, UpdateUserDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) throw new KeyNotFoundException("User not found");

        if (!string.IsNullOrEmpty(dto.Username))
        {
            var taken = await _db.Users.AnyAsync(u => u.Username == dto.Username && u.Id != id);
            if (taken) throw new InvalidOperationException("Username already exists");
            user.Username = dto.Username;
        }

        if (!string.IsNullOrEmpty(dto.NewPassword))
        {
            if (string.IsNullOrEmpty(dto.CurrentPassword) ||
                !BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password))
            {
                throw new UnauthorizedAccessException("Current password is incorrect");
            }
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        }

        await _db.SaveChangesAsync();
        return user;
    }
}
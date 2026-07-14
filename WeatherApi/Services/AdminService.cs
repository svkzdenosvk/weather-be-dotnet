using Microsoft.EntityFrameworkCore;
using WeatherApi.Models;

namespace WeatherApi.Services;

public class AdminService
{
    private readonly ApplicationDbContext _db;

    public AdminService(ApplicationDbContext db) => _db = db;

    public async Task<List<User>> GetAllUsers()
        => await _db.Users.ToListAsync();

    public async Task DeleteUser(string id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) throw new KeyNotFoundException("User not found");

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
    }

    public async Task<User> UpdateRole(string id, Role role)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) throw new KeyNotFoundException("User not found");

        user.Role = role;
        await _db.SaveChangesAsync();
        return user;
    }
}
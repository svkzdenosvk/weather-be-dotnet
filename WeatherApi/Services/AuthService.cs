using Microsoft.EntityFrameworkCore;
using WeatherApi.Models;

namespace WeatherApi.Services;

public class AuthService
{
    private readonly ApplicationDbContext _db;

    public AuthService(ApplicationDbContext db) => _db = db;

    public async Task<User> Register(string username, string password)
    {
        var exists = await _db.Users.AnyAsync(u => u.Username == username);
        if (exists) throw new InvalidOperationException("Username already exists"); // v controlleri -> 409

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = username,
            Password = BCrypt.Net.BCrypt.HashPassword(password),
            Role = Role.USER,
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User> ValidateUser(string username, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null) throw new UnauthorizedAccessException("Invalid credentials");

        var valid = BCrypt.Net.BCrypt.Verify(password, user.Password);
        if (!valid) throw new UnauthorizedAccessException("Invalid credentials");

        return user;
    }

    public async Task<bool> UsernameExists(string username)
        => await _db.Users.AnyAsync(u => u.Username == username);
}
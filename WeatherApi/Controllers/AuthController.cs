using Microsoft.AspNetCore.Mvc;
using WeatherApi.Dtos;
using WeatherApi.Models;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly JwtService _jwt;
    private readonly ApplicationDbContext _db;
    private readonly bool _isProduction;

    public AuthController(AuthService authService, JwtService jwt, ApplicationDbContext db, IWebHostEnvironment env)
    {
        _authService = authService;
        _jwt = jwt;
        _db = db;
        _isProduction = env.IsProduction();
    }

    private CookieOptions CookieOpts(TimeSpan maxAge) => new()
    {
        HttpOnly = true,
        Secure = _isProduction,
        SameSite = _isProduction ? SameSiteMode.None : SameSiteMode.Lax,
        Path = "/",
        MaxAge = maxAge,
    };

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            var user = await _authService.ValidateUser(dto.Username, dto.Password);

            var shortToken = _jwt.SignShortToken(user.Id, user.Username, user.Role);
            var longToken = _jwt.SignLongToken(user.Id);

            Response.Cookies.Append("shortTerm_token", shortToken, CookieOpts(TimeSpan.FromMinutes(15)));
            Response.Cookies.Append("longTerm_token", longToken, CookieOpts(TimeSpan.FromDays(7)));

            return Ok(new { user = new { id = user.Id, username = user.Username, role = user.Role.ToString() } });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        try
        {
            var user = await _authService.Register(dto.Username, dto.Password);
            return StatusCode(201, new { message = "User registered successfully", userId = user.Id });
        }
        catch (InvalidOperationException)
        {
            return Conflict(new { message = "Username already exists" });
        }
    }

    [HttpGet("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("shortTerm_token");
        Response.Cookies.Delete("longTerm_token");
        return Ok(new { success = true });
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var shortToken = Request.Cookies["shortTerm_token"];
        var longToken = Request.Cookies["longTerm_token"];

        if (!string.IsNullOrEmpty(shortToken))
        {
            var principal = _jwt.VerifyShortToken(shortToken);
            var id = principal?.FindFirst("id")?.Value;
            if (id != null)
            {
                var user = await _db.Users.FindAsync(id);
                if (user != null)
                    return Ok(new { isLoggedIn = true, user = new { user.Id, user.Username, role = user.Role.ToString() } });
            }
        }

        if (string.IsNullOrEmpty(longToken)) return Ok(new { isLoggedIn = false });

        var longPrincipal = _jwt.VerifyLongToken(longToken);
        var longId = longPrincipal?.FindFirst("id")?.Value;
        if (longId == null) return Ok(new { isLoggedIn = false });

        var userByLong = await _db.Users.FindAsync(longId);
        if (userByLong == null) return Ok(new { isLoggedIn = false });

        var newShortToken = _jwt.SignShortToken(userByLong.Id, userByLong.Username, userByLong.Role);
        Response.Cookies.Append("shortTerm_token", newShortToken, CookieOpts(TimeSpan.FromMinutes(15)));

        return Ok(new { isLoggedIn = true, user = new { userByLong.Id, userByLong.Username, role = userByLong.Role.ToString() } });
    }

    [HttpGet("check-username/{username}")]
    public async Task<IActionResult> CheckUsername(string username)
    {
        var exists = await _authService.UsernameExists(username);
        return Ok(new { available = !exists });
    }
}
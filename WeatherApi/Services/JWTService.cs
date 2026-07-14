using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using WeatherApi.Models;

namespace WeatherApi.Services;

public class JwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    private SymmetricSecurityKey GetKey(string configKey)
        => new(Encoding.UTF8.GetBytes(_config[configKey]!));

    public string SignShortToken(string userId, string username, Role role)
    {
        var claims = new[]
        {
            new Claim("id", userId),
            new Claim("username", username),
            new Claim("role", role.ToString()),
        };

        return CreateToken(claims, GetKey("Jwt:ShortSecret"), TimeSpan.FromMinutes(15));
    }

    public string SignLongToken(string userId)
    {
        var claims = new[] { new Claim("id", userId) };
        return CreateToken(claims, GetKey("Jwt:LongSecret"), TimeSpan.FromDays(7));
    }

    private string CreateToken(Claim[] claims, SymmetricSecurityKey key, TimeSpan expiry)
    {
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.Add(expiry),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal? VerifyShortToken(string token) => Verify(token, GetKey("Jwt:ShortSecret"));
    public ClaimsPrincipal? VerifyLongToken(string token) => Verify(token, GetKey("Jwt:LongSecret"));

    private ClaimsPrincipal? Verify(string token, SymmetricSecurityKey key)
    {
        var handler = new JwtSecurityTokenHandler();
        try
        {
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                IssuerSigningKey = key,
            }, out _);
            return principal;
        }
        catch
        {
            return null;
        }
    }
}
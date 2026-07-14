using System.ComponentModel.DataAnnotations;

namespace WeatherApi.Dtos;

public class UpdateUserDto
{
    [MinLength(3), MaxLength(20)]
    public string? Username { get; set; }

    public string? CurrentPassword { get; set; }

    [MinLength(6), MaxLength(128)]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*[0-9]).+$",
        ErrorMessage = "Password must contain an uppercase letter and a number")]
    public string? NewPassword { get; set; }
}
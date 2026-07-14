using System.ComponentModel.DataAnnotations;

namespace WeatherApi.Dtos;

public class RegisterDto
{
    [Required, MinLength(3), MaxLength(20)]
    public string Username { get; set; } = default!;

    [Required, MinLength(6), MaxLength(128)]
    // [RegularExpression(@".*[A-Z].*", ErrorMessage = "Password must contain uppercase letter")]
    // [RegularExpression(@".*[0-9].*", ErrorMessage = "Password must contain a number")]
   
    //if separated messages - FluentValidation package
    [RegularExpression(@"^(?=.*[A-Z])(?=.*[0-9]).+$",
    ErrorMessage = "Password must contain an uppercase letter and a number")]
    public string Password { get; set; } = default!;
}


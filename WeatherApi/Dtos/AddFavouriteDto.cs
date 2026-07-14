using System.ComponentModel.DataAnnotations;

namespace WeatherApi.Dtos;

public class AddFavouriteDto
{
    [Required] public string Name { get; set; } = default!;
    [Required] public string Country { get; set; } = default!;
    [Required] public double Lat { get; set; }
    [Required] public double Lon { get; set; }
}
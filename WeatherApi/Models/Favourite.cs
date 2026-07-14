using System;
using System.Collections.Generic;

namespace WeatherApi.Models;

public partial class Favourite
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Country { get; set; } = null!;

    public double Lat { get; set; }

    public double Lon { get; set; }

    public string UserId { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace WeatherApi.Models;

public partial class User
{
    public string Id { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public Role Role { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();
}
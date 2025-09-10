using System;
using System.Collections.Generic;

namespace Religion.Models;

public partial class Leader
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? PlacesOfWorship { get; set; }

    public string? Location { get; set; }

    public DateTime? DateCreated { get; set; }
}

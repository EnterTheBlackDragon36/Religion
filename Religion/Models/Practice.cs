using System;
using System.Collections.Generic;

namespace Religion.Models;

public partial class Practice
{
    public int Id { get; set; }

    public string? PracticeName { get; set; }

    public string? Rituals { get; set; }

    public DateTime? DateCreated { get; set; }
}

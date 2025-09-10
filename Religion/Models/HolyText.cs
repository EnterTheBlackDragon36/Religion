using System;
using System.Collections.Generic;

namespace Religion.Models;

public partial class HolyText
{
    public int Id { get; set; }

    public string? TextTitle { get; set; }

    public string? Language { get; set; }

    public string? KeyVerses { get; set; }

    public DateTime? DateCreated { get; set; }
}

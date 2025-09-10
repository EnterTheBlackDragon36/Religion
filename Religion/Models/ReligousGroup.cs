using System;
using System.Collections.Generic;

namespace Religion.Models;

public partial class ReligousGroup
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Origin { get; set; }

    public int? FounderId { get; set; }

    public DateTime? DateCreated { get; set; }
}

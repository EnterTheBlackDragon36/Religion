using System;
using System.Collections.Generic;

namespace Religion.Models;

public partial class Belief
{
    public int Id { get; set; }

    public int? ReligiousGroupId { get; set; }

    public string? BeliefStatement { get; set; }

    public string? Description { get; set; }

    public DateTime? DateCreated { get; set; }
}

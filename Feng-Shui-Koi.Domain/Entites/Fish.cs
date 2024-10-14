using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class Fish
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string Size { get; set; } = null!;

    public string? Description { get; set; }

    public string? UrlImg { get; set; }

    public Guid ItemTypeId { get; set; }

    public virtual ICollection<Harmony> Harmonies { get; set; } = new List<Harmony>();

    public virtual ItemType ItemType { get; set; } = null!;
}

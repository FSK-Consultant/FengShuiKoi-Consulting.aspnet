using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class Harmony
{
    public Guid Id { get; set; }

    public Guid FishId { get; set; }

    public Guid PondId { get; set; }

    public int Point { get; set; }

    public string? Description { get; set; }

    public virtual Fish Fish { get; set; } = null!;

    public virtual Pond Pond { get; set; } = null!;
}

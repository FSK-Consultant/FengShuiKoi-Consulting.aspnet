using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class Pond
{
    public Guid Id { get; set; }

    public string? Material { get; set; }

    public string? WaterLevel { get; set; }

    public Guid ItemTypeId { get; set; }

    public string? Description { get; set; }

    public virtual ItemType ItemType { get; set; } = null!;
}

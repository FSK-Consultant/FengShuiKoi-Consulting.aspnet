using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class Fish
{
    public Guid Id { get; set; }

    public string Specie { get; set; } = null!;

    public string? Color { get; set; }

    public Guid? ItemTypeId { get; set; }

    public string? Description { get; set; }

    public virtual ItemType? ItemType { get; set; }
}

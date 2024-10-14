using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class LifePath
{
    public Guid Id { get; set; }

    public int LifePathNumber { get; set; }

    public Guid FengShuiId { get; set; }

    public virtual FengShui FengShui { get; set; } = null!;
}

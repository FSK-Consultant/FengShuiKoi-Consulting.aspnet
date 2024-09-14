using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class Consulting
{
    public Guid Id { get; set; }

    public string? Description { get; set; }

    public DateTime? CreateAt { get; set; }

    public Guid UserId { get; set; }

    public Guid FengShuiId { get; set; }

    public virtual ICollection<ConsultingDetail> ConsultingDetails { get; set; } = new List<ConsultingDetail>();

    public virtual FengShui FengShui { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}

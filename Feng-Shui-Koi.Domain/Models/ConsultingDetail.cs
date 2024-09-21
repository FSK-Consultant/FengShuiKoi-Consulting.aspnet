using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class ConsultingDetail
{
    public Guid Id { get; set; }

    public string ItemType { get; set; } = null!;

    public Guid ItemId { get; set; }

    public Guid ConsultingId { get; set; }

    public virtual Consulting Consulting { get; set; } = null!;

    public virtual ItemType Item { get; set; } = null!;
}

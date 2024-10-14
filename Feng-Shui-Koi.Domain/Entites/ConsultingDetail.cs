using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class ConsultingDetail
{
    public Guid Id { get; set; }

    public Guid ItemTypeId { get; set; }

    public Guid ItemId { get; set; }

    public Guid ConsultingId { get; set; }

    public virtual Consulting Consulting { get; set; } = null!;

    public virtual ItemType ItemType { get; set; } = null!;
}

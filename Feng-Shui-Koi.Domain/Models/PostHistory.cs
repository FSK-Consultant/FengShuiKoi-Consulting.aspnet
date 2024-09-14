using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class PostHistory
{
    public Guid Id { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CreateAt { get; set; }

    public string? Description { get; set; }

    public Guid PostId { get; set; }

    public virtual Post Post { get; set; } = null!;
}

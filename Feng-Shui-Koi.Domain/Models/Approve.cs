using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class Approve
{
    public Guid Id { get; set; }

    public DateTime? CreateAt { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public Guid PostId { get; set; }

    public Guid AdminAccountId { get; set; }

    public virtual AdminAccount AdminAccount { get; set; } = null!;

    public virtual Post Post { get; set; } = null!;
}

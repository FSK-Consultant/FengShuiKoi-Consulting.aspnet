using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class PaymendPlan
{
    public Guid Id { get; set; }

    public int Amount { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreateAt { get; set; }

    public DateOnly? UpdateAt { get; set; }

    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
}

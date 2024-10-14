using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class PaymentPlan
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public int ExpiredDay { get; set; }

    public virtual ICollection<Advertising> Advertisings { get; set; } = new List<Advertising>();
}

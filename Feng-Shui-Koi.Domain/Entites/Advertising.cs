using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class Advertising
{
    public Guid Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public DateTime? CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public string UrlImg { get; set; } = null!;

    public DateTime ExpiredAt { get; set; }

    public string Status { get; set; } = null!;

    public string ItemTypeName { get; set; } = null!;

    public Guid UserId { get; set; }

    public Guid PaymentPlanId { get; set; }

    public virtual PaymentPlan PaymentPlan { get; set; } = null!;

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;
}

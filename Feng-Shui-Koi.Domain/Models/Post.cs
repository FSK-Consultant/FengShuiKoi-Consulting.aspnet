using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class Post
{
    public Guid Id { get; set; }

    public string? Topic { get; set; }

    public string? Description { get; set; }

    public DateTime? CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public string? UrlImg { get; set; }

    public Guid UserId { get; set; }

    public Guid PaymentPlanId { get; set; }

    public Guid ItemTypeId { get; set; }

    public virtual ICollection<Approve> Approves { get; set; } = new List<Approve>();

    public virtual ItemType ItemType { get; set; } = null!;

    public virtual PaymendPlan PaymentPlan { get; set; } = null!;

    public virtual ICollection<PostHistory> PostHistories { get; set; } = new List<PostHistory>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;
}

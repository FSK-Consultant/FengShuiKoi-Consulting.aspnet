using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class Transaction
{
    public Guid Id { get; set; }

    public DateTime CreateAt { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public decimal Amount { get; set; }

    public Guid AdvertisingId { get; set; }

    public virtual Advertising Advertising { get; set; } = null!;
}

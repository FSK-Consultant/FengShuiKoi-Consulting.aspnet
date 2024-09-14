using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class Transaction
{
    public Guid Id { get; set; }

    public DateTime CreateAt { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public Guid PostId { get; set; }

    public string PaymentMethod { get; set; } = null!;

    public int Amount { get; set; }

    public virtual Post Post { get; set; } = null!;
}

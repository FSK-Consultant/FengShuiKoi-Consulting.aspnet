using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class Blog
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public string Status { get; set; } = null!;

    public string? UrlImg { get; set; }

    public Guid UserId { get; set; }

    public virtual User User { get; set; } = null!;
}

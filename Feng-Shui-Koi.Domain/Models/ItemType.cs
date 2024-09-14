using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class ItemType
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? UrlImg { get; set; }

    public virtual ICollection<Fish> Fish { get; set; } = new List<Fish>();

    public virtual ICollection<Pond> Ponds { get; set; } = new List<Pond>();

    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
}

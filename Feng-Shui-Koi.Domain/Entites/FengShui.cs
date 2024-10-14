using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class FengShui
{
    public Guid Id { get; set; }

    public string Element { get; set; } = null!;

    public string Direction { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string LuckyNumber { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Consulting> Consultings { get; set; } = new List<Consulting>();

    public virtual ICollection<LifePath> LifePaths { get; set; } = new List<LifePath>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}

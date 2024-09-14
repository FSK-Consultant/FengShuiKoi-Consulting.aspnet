using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string? FullName { get; set; }

    public string Password { get; set; } = null!;

    public string? Email { get; set; }

    public DateTime? CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public string? UrlImg { get; set; }

    public string Status { get; set; } = null!;

    public string? Gender { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public virtual ICollection<Consulting> Consultings { get; set; } = new List<Consulting>();

    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
}

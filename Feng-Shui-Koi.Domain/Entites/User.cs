using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Entites;

public partial class User
{
    public Guid Id { get; set; }

    public string? FullName { get; set; }

    public string Password { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateTime? CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public string? UrlImg { get; set; }

    public string Status { get; set; } = null!;

    public string? Gender { get; set; }

    public DateOnly Birthdate { get; set; }

    public string? Email { get; set; }

    public string Role { get; set; } = null!;

    public Guid FengShuiId { get; set; }

    public virtual ICollection<Advertising> Advertisings { get; set; } = new List<Advertising>();

    public virtual ICollection<Blog> Blogs { get; set; } = new List<Blog>();

    public virtual FengShui FengShui { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class AdminAccount
{
    public Guid Id { get; set; }

    public string? FullName { get; set; }

    public string Status { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public Guid RoleId { get; set; }

    public virtual ICollection<Approve> Approves { get; set; } = new List<Approve>();

    public virtual Role Role { get; set; } = null!;
}

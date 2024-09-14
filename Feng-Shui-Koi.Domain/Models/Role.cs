using System;
using System.Collections.Generic;

namespace Feng_Shui_Koi.Domain.Models;

public partial class Role
{
    public Guid Id { get; set; }

    public string RoleName { get; set; } = null!;

    public string? Desccription { get; set; }

    public virtual ICollection<AdminAccount> AdminAccounts { get; set; } = new List<AdminAccount>();
}

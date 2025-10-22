using System;
using System.Collections.Generic;

namespace UserManag.EFModels;

public partial class AppGroup
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<AppPermission> Permissions { get; set; } = new List<AppPermission>();

    public virtual ICollection<AppUser> Users { get; set; } = new List<AppUser>();
}

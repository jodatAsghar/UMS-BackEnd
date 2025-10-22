using System;
using System.Collections.Generic;

namespace UserManag.EFModels;

public partial class AppPermission
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<AppGroup> Groups { get; set; } = new List<AppGroup>();
}

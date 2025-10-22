using System;
using System.Collections.Generic;

namespace UserManag.EFModels;

public partial class AppDepartment
{
    public int Id { get; set; }

    public string DepartmentId { get; set; } = null!;

    public string DepartmentCode { get; set; } = null!;

    public string DepartmentName { get; set; } = null!;

    public string? Description { get; set; }

    public string? HeadOfDepartment { get; set; }

    public string? ContactEmail { get; set; }

    public string? ContactPhone { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid Guid { get; set; }

    public virtual ICollection<AppUser> AppUsers { get; set; } = new List<AppUser>();
}

using System;
using System.Collections.Generic;

namespace UserManag.EFModels;

public partial class AppUser
{
    public int Id { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }

    public string? Email { get; set; }

    public string? Passwordhash { get; set; }

    public string? Salt { get; set; }

    public bool? Isactive { get; set; }

    public string? ContactInfo { get; set; }

    public string? Desigination { get; set; }

    public int? DepartmentId { get; set; }

    public string? Bio { get; set; }

    public string? Avatar { get; set; }

    public string? Location { get; set; }

    public DateOnly? JoinDate { get; set; }

    public int? OrganizationId { get; set; }

    public string? Website { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual AppDepartment? Department { get; set; }

    public virtual AppOrganization? Organization { get; set; }

    public virtual ICollection<AppGroup> Groups { get; set; } = new List<AppGroup>();
}

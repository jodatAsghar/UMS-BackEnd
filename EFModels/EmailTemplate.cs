using System;
using System.Collections.Generic;

namespace UserManag.EFModels;

public partial class EmailTemplate
{
    public int Id { get; set; }

    public string Subject { get; set; } = null!;

    public string Template { get; set; } = null!;

    public string Code { get; set; } = null!;
}

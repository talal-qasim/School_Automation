using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class PermissionTable
{
    public int PermissionId { get; set; }

    public string PermissionName { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<RoleTable> Roles { get; set; } = new List<RoleTable>();
}

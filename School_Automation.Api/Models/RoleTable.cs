using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class RoleTable
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<PermissionTable> Permissions { get; set; } = new List<PermissionTable>();

    public virtual ICollection<UserTable> Users { get; set; } = new List<UserTable>();
}

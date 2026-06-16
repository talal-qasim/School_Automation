using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class AuditLogTable
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string ActionType { get; set; } = null!;

    public string? EntityName { get; set; }

    public int? EntityId { get; set; }

    public string? Details { get; set; }

    public DateTime Timestamp { get; set; }
}

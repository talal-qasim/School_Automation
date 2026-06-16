using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class AttendanceEditLog
{
    public int LogId { get; set; }

    public int AttendanceId { get; set; }

    public int EditedByTeacherId { get; set; }

    public DateTime? EditedOn { get; set; }

    public string? OldStatus { get; set; }

    public string? NewStatus { get; set; }

    public string? Reason { get; set; }
}

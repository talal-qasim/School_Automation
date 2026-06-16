using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class ConcessionHistoryTable
{
    public int HistoryId { get; set; }

    public int EnrollmentId { get; set; }

    public int ChangedByAdminId { get; set; }

    public string? OldConcessionType { get; set; }

    public string? NewConcessionType { get; set; }

    public decimal? OldConcessionValue { get; set; }

    public decimal? NewConcessionValue { get; set; }

    public DateTime? ChangedOn { get; set; }

    public string? Reason { get; set; }
}

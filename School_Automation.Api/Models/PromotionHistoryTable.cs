using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class PromotionHistoryTable
{
    public int PromotionId { get; set; }

    public int StudentId { get; set; }

    public int FromClassId { get; set; }

    public int ToClassId { get; set; }

    public int FromYearId { get; set; }

    public int ToYearId { get; set; }

    public string PromotionStatus { get; set; } = null!;

    public int PromotedByAdminId { get; set; }

    public string? OverrideReason { get; set; }

    public DateTime? PromotedOn { get; set; }

    public virtual ClassTable FromClass { get; set; } = null!;

    public virtual StudentTable Student { get; set; } = null!;

    public virtual ClassTable ToClass { get; set; } = null!;
}

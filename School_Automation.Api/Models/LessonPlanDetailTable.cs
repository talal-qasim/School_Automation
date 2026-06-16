using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class LessonPlanDetailTable
{
    public int DetailId { get; set; }

    public int LessonPlanId { get; set; }

    public DateOnly LessonDate { get; set; }

    public string Topic { get; set; } = null!;

    public string? Description { get; set; }

    public string ProgressStatus { get; set; } = null!;

    public DateOnly? CompletedOn { get; set; }

    public string? CompletionNotes { get; set; }

    public virtual LessonPlanTable LessonPlan { get; set; } = null!;
}

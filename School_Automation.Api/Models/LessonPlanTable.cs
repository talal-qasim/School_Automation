using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class LessonPlanTable
{
    public int LessonPlanId { get; set; }

    public int TeacherId { get; set; }

    public int ClassId { get; set; }

    public int SubjectId { get; set; }

    public string Month { get; set; } = null!;

    public string Year { get; set; } = null!;

    public string? Status { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? FilePath { get; set; }

    public int? InchargeApprovedBy { get; set; }

    public DateTime? InchargeApprovedOn { get; set; }

    public int? AdminApprovedBy { get; set; }

    public DateTime? AdminApprovedOn { get; set; }

    public int? SectionId { get; set; }

    public string? ReturnReason { get; set; }

    public virtual ClassTable Class { get; set; } = null!;

    public virtual ICollection<LessonPlanDetailTable> LessonPlanDetailTables { get; set; } = new List<LessonPlanDetailTable>();

    public virtual SectionTable? Section { get; set; }

    public virtual SubjectTable Subject { get; set; } = null!;

    public virtual TeacherTable Teacher { get; set; } = null!;
}

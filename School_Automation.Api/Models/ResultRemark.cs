using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class ResultRemark
{
    public int RemarkId { get; set; }

    public int EnrollmentId { get; set; }

    public string SpellName { get; set; } = null!;

    public string? Remarks { get; set; }

    public int AddedByTeacherId { get; set; }

    public DateTime? AddedOn { get; set; }

    public string AssessmentType { get; set; } = null!;

    public string? MonthName { get; set; }

    public virtual EnrollmentTable Enrollment { get; set; } = null!;
}

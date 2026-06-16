using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class ResultTable
{
    public int ResultId { get; set; }

    public int EnrollmentId { get; set; }

    public int SubjectId { get; set; }

    public string SpellName { get; set; } = null!;

    public int MarksObtained { get; set; }

    public int TotalMarks { get; set; }

    public string Grade { get; set; } = null!;

    public int EnteredByTeacherId { get; set; }

    public int? ApprovedByAdminId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public int? InchargeApprovedBy { get; set; }

    public DateTime? InchargeApprovedOn { get; set; }

    public int? AdminApprovedBy { get; set; }

    public DateTime? AdminApprovedOn { get; set; }

    public string AssessmentType { get; set; } = null!;

    public string? MonthName { get; set; }

    public string? ReturnReason { get; set; }

    public virtual UserTable? ApprovedByAdmin { get; set; }

    public virtual EnrollmentTable Enrollment { get; set; } = null!;

    public virtual TeacherTable EnteredByTeacher { get; set; } = null!;

    public virtual SubjectTable Subject { get; set; } = null!;
}

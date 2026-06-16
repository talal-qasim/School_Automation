using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class AttendanceTable
{
    public int AttendanceId { get; set; }

    public int EnrollmentId { get; set; }

    public DateOnly Date { get; set; }

    public string Status { get; set; } = null!;

    public int MarkedByTeacherId { get; set; }

    public DateTime MarkedOn { get; set; }

    public string? LeaveReason { get; set; }

    public string? LeaveType { get; set; }

    public virtual EnrollmentTable Enrollment { get; set; } = null!;

    public virtual TeacherTable MarkedByTeacher { get; set; } = null!;
}

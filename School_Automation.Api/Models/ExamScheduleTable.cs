using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class ExamScheduleTable
{
    public int ScheduleId { get; set; }

    public string SpellName { get; set; } = null!;

    public int ClassId { get; set; }

    public DateOnly ExamDate { get; set; }

    public string DayName { get; set; } = null!;

    public int? SubjectId { get; set; }

    public bool IsOff { get; set; }

    public DateOnly ResultDeclareDate { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int AcademicYearId { get; set; }

    public virtual AcademicYearTable AcademicYear { get; set; } = null!;

    public virtual ClassTable Class { get; set; } = null!;

    public virtual SubjectTable? Subject { get; set; }
}

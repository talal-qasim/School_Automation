using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class TeacherAssignmentTable
{
    public int AssignmentId { get; set; }

    public int TeacherId { get; set; }

    public int ClassId { get; set; }

    public int SubjectId { get; set; }

    public int YearId { get; set; }

    public int? SectionId { get; set; }

    public virtual ClassTable Class { get; set; } = null!;

    public virtual SectionTable? Section { get; set; }

    public virtual SubjectTable Subject { get; set; } = null!;

    public virtual TeacherTable Teacher { get; set; } = null!;

    public virtual AcademicYearTable Year { get; set; } = null!;
}

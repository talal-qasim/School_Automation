using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class PromotionTable
{
    public int PromotionId { get; set; }

    public int EnrollmentId { get; set; }

    public int FromClassId { get; set; }

    public int ToClassId { get; set; }

    public int AcademicYearId { get; set; }

    public DateTime PromotedOn { get; set; }

    public int PromotedByAdminId { get; set; }

    public virtual AcademicYearTable AcademicYear { get; set; } = null!;

    public virtual EnrollmentTable Enrollment { get; set; } = null!;

    public virtual ClassTable FromClass { get; set; } = null!;

    public virtual UserTable PromotedByAdmin { get; set; } = null!;

    public virtual ClassTable ToClass { get; set; } = null!;
}

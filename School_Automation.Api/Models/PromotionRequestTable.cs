using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class PromotionRequestTable
{
    public int PromotionId { get; set; }

    public int StudentId { get; set; }

    public int CurrentClassId { get; set; }

    public int ProposedClassId { get; set; }

    public int RequestedByTeacherId { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedOn { get; set; }

    public virtual ClassTable CurrentClass { get; set; } = null!;

    public virtual ClassTable ProposedClass { get; set; } = null!;

    public virtual TeacherTable RequestedByTeacher { get; set; } = null!;

    public virtual StudentTable Student { get; set; } = null!;
}

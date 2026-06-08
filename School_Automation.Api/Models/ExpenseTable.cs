using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class ExpenseTable
{
    public int ExpenseId { get; set; }

    public string Category { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Amount { get; set; }

    public DateOnly ExpenseDate { get; set; }

    public int AcademicYearId { get; set; }

    public int RecordedByAdminId { get; set; }

    public virtual AcademicYearTable AcademicYear { get; set; } = null!;

    public virtual UserTable RecordedByAdmin { get; set; } = null!;
}

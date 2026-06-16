using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class AcademicYearTable
{
    public int YearId { get; set; }

    public string YearName { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public virtual ICollection<EnrollmentTable> EnrollmentTables { get; set; } = new List<EnrollmentTable>();

    public virtual ICollection<ExamScheduleTable> ExamScheduleTables { get; set; } = new List<ExamScheduleTable>();

    public virtual ICollection<ExpenseTable> ExpenseTables { get; set; } = new List<ExpenseTable>();

    public virtual ICollection<FeeSettingsTable> FeeSettingsTables { get; set; } = new List<FeeSettingsTable>();

    public virtual ICollection<FeeStructureTable> FeeStructureTables { get; set; } = new List<FeeStructureTable>();

    public virtual ICollection<PromotionTable> PromotionTables { get; set; } = new List<PromotionTable>();

    public virtual ICollection<TeacherAssignmentTable> TeacherAssignmentTables { get; set; } = new List<TeacherAssignmentTable>();
}

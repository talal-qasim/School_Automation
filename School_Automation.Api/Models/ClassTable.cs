using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class ClassTable
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public int? SortOrder { get; set; }

    public int? NextClassId { get; set; }

    public string? ClassCode { get; set; }

    public virtual ICollection<EnrollmentTable> EnrollmentTables { get; set; } = new List<EnrollmentTable>();

    public virtual ICollection<ExamScheduleTable> ExamScheduleTables { get; set; } = new List<ExamScheduleTable>();

    public virtual ICollection<FeeStructureTable> FeeStructureTables { get; set; } = new List<FeeStructureTable>();

    public virtual ICollection<ClassTable> InverseNextClass { get; set; } = new List<ClassTable>();

    public virtual ICollection<LessonPlanTable> LessonPlanTables { get; set; } = new List<LessonPlanTable>();

    public virtual ClassTable? NextClass { get; set; }

    public virtual ICollection<PromotionHistoryTable> PromotionHistoryTableFromClasses { get; set; } = new List<PromotionHistoryTable>();

    public virtual ICollection<PromotionHistoryTable> PromotionHistoryTableToClasses { get; set; } = new List<PromotionHistoryTable>();

    public virtual ICollection<PromotionRequestTable> PromotionRequestTableCurrentClasses { get; set; } = new List<PromotionRequestTable>();

    public virtual ICollection<PromotionRequestTable> PromotionRequestTableProposedClasses { get; set; } = new List<PromotionRequestTable>();

    public virtual ICollection<PromotionTable> PromotionTableFromClasses { get; set; } = new List<PromotionTable>();

    public virtual ICollection<PromotionTable> PromotionTableToClasses { get; set; } = new List<PromotionTable>();

    public virtual ICollection<SectionTable> SectionTables { get; set; } = new List<SectionTable>();

    public virtual ICollection<SubjectTable> SubjectTables { get; set; } = new List<SubjectTable>();

    public virtual ICollection<TeacherAssignmentTable> TeacherAssignmentTables { get; set; } = new List<TeacherAssignmentTable>();

    public virtual ICollection<TeacherTable> TeacherTables { get; set; } = new List<TeacherTable>();
}

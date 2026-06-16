using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class SectionTable
{
    public int SectionId { get; set; }

    public int ClassId { get; set; }

    public string SectionName { get; set; } = null!;

    public int? InchargeTeacherId { get; set; }

    public bool IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public virtual ClassTable Class { get; set; } = null!;

    public virtual ICollection<EnrollmentTable> EnrollmentTables { get; set; } = new List<EnrollmentTable>();

    public virtual TeacherTable? InchargeTeacher { get; set; }

    public virtual ICollection<LessonPlanTable> LessonPlanTables { get; set; } = new List<LessonPlanTable>();

    public virtual ICollection<NoticeBoardTable> NoticeBoardTables { get; set; } = new List<NoticeBoardTable>();

    public virtual ICollection<TeacherAssignmentTable> TeacherAssignmentTables { get; set; } = new List<TeacherAssignmentTable>();
}

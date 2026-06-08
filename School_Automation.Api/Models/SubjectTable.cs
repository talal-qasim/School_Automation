using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class SubjectTable
{
    public int SubjectId { get; set; }

    public string SubjectName { get; set; } = null!;

    public int ClassId { get; set; }

    public virtual ClassTable Class { get; set; } = null!;

    public virtual ICollection<ExamScheduleTable> ExamScheduleTables { get; set; } = new List<ExamScheduleTable>();

    public virtual ICollection<LessonPlanTable> LessonPlanTables { get; set; } = new List<LessonPlanTable>();

    public virtual ICollection<ResultTable> ResultTables { get; set; } = new List<ResultTable>();

    public virtual ICollection<TeacherAssignmentTable> TeacherAssignmentTables { get; set; } = new List<TeacherAssignmentTable>();
}

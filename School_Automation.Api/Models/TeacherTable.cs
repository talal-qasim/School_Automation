using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class TeacherTable
{
    public int TeacherId { get; set; }

    public string FullName { get; set; } = null!;

    public string FatherName { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Gender { get; set; } = null!;

    public string Cnic { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Qualification { get; set; } = null!;

    public string? PreviousSchool { get; set; }

    public string Address { get; set; } = null!;

    public DateTime? RegisteredOn { get; set; }

    public string? Status { get; set; }

    public string? Cvpath { get; set; }

    public string? PhotoPath { get; set; }

    public string? SubjectSpecialization { get; set; }

    public int? InchargeClassId { get; set; }

    public virtual ICollection<AttendanceTable> AttendanceTables { get; set; } = new List<AttendanceTable>();

    public virtual ClassTable? InchargeClass { get; set; }

    public virtual ICollection<LessonPlanTable> LessonPlanTables { get; set; } = new List<LessonPlanTable>();

    public virtual ICollection<PromotionRequestTable> PromotionRequestTables { get; set; } = new List<PromotionRequestTable>();

    public virtual ICollection<ResultTable> ResultTables { get; set; } = new List<ResultTable>();

    public virtual ICollection<SalaryTable> SalaryTables { get; set; } = new List<SalaryTable>();

    public virtual SectionTable? SectionTable { get; set; }

    public virtual ICollection<TeacherAssignmentTable> TeacherAssignmentTables { get; set; } = new List<TeacherAssignmentTable>();

    public virtual ICollection<TeacherSalaryStructure> TeacherSalaryStructures { get; set; } = new List<TeacherSalaryStructure>();
}

using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class StudentTable
{
    public int StudentId { get; set; }

    public string FullName { get; set; } = null!;

    public string FatherName { get; set; } = null!;

    public string FatherOccupation { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Gender { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Bform { get; set; } = null!;

    public string Address { get; set; } = null!;

    public DateTime? RegisteredOn { get; set; }

    public string? Status { get; set; }

    public string? Email { get; set; }

    public string? PhotoPath { get; set; }

    public string? RollNumber { get; set; }

    public string? AcademicYear { get; set; }

    public string StudentType { get; set; } = null!;

    public string? RegistrationNumber { get; set; }

    public virtual ICollection<EnrollmentTable> EnrollmentTables { get; set; } = new List<EnrollmentTable>();

    public virtual ICollection<FeeCollectionTable> FeeCollectionTables { get; set; } = new List<FeeCollectionTable>();

    public virtual ICollection<PromotionHistoryTable> PromotionHistoryTables { get; set; } = new List<PromotionHistoryTable>();

    public virtual ICollection<PromotionRequestTable> PromotionRequestTables { get; set; } = new List<PromotionRequestTable>();
}

using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class EnrollmentTable
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    public int ClassId { get; set; }

    public int AcademicYearId { get; set; }

    public string? RollNumber { get; set; }

    public decimal AdmissionFee { get; set; }

    public decimal MonthlyFee { get; set; }

    public string? Section { get; set; }

    public string Status { get; set; } = null!;

    public DateTime EnrolledOn { get; set; }

    public string? ConcessionType { get; set; }

    public string? ConcessionOn { get; set; }

    public decimal? ConcessionValue { get; set; }

    public decimal? ActualMonthlyFee { get; set; }

    public decimal? ActualAdmissionFee { get; set; }

    public int? SectionId { get; set; }

    public DateOnly? LeftOn { get; set; }

    public string? LeftReason { get; set; }

    public virtual AcademicYearTable AcademicYear { get; set; } = null!;

    public virtual ICollection<AttendanceTable> AttendanceTables { get; set; } = new List<AttendanceTable>();

    public virtual ClassTable Class { get; set; } = null!;

    public virtual ICollection<FeeLedgerTable> FeeLedgerTables { get; set; } = new List<FeeLedgerTable>();

    public virtual ICollection<FeePaymentTable> FeePaymentTables { get; set; } = new List<FeePaymentTable>();

    public virtual ICollection<PromotionTable> PromotionTables { get; set; } = new List<PromotionTable>();

    public virtual ICollection<ResultRemark> ResultRemarks { get; set; } = new List<ResultRemark>();

    public virtual ICollection<ResultTable> ResultTables { get; set; } = new List<ResultTable>();

    public virtual SectionTable? SectionNavigation { get; set; }

    public virtual StudentTable Student { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class FeeLedgerTable
{
    public int LedgerId { get; set; }

    public int EnrollmentId { get; set; }

    public string FeeType { get; set; } = null!;

    public string MonthName { get; set; } = null!;

    public string YearLabel { get; set; } = null!;

    public decimal BaseFee { get; set; }

    public decimal ConcessionAmount { get; set; }

    public decimal Fine { get; set; }

    public decimal? NetPayable { get; set; }

    public decimal AmountPaid { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? DueDate { get; set; }

    public DateTime? CreatedOn { get; set; }

    public virtual EnrollmentTable Enrollment { get; set; } = null!;

    public virtual ICollection<FeePaymentTable> FeePaymentTables { get; set; } = new List<FeePaymentTable>();
}

using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class FeePaymentTable
{
    public int PaymentId { get; set; }

    public int EnrollmentId { get; set; }

    public string Month { get; set; } = null!;

    public string Year { get; set; } = null!;

    public decimal AmountPaid { get; set; }

    public DateOnly PaymentDate { get; set; }

    public string ReceiptNumber { get; set; } = null!;

    public int CollectedByAdminId { get; set; }

    public int? LedgerId { get; set; }

    public virtual UserTable CollectedByAdmin { get; set; } = null!;

    public virtual EnrollmentTable Enrollment { get; set; } = null!;

    public virtual FeeLedgerTable? Ledger { get; set; }
}

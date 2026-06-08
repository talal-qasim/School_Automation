using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class FeeCollectionTable
{
    public int CollectionId { get; set; }

    public int StudentId { get; set; }

    public decimal AmountPaid { get; set; }

    public string Month { get; set; } = null!;

    public string Year { get; set; } = null!;

    public DateOnly PaymentDate { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedOn { get; set; }

    public virtual StudentTable Student { get; set; } = null!;
}

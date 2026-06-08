using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class SalaryTable
{
    public int SalaryId { get; set; }

    public int TeacherId { get; set; }

    public string Month { get; set; } = null!;

    public string Year { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly PaymentDate { get; set; }

    public string SlipNumber { get; set; } = null!;

    public int PaidByAdminId { get; set; }

    public virtual UserTable PaidByAdmin { get; set; } = null!;

    public virtual TeacherTable Teacher { get; set; } = null!;
}

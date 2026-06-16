using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class FeeStructureTable
{
    public int FeeId { get; set; }

    public int ClassId { get; set; }

    public decimal MonthlyFee { get; set; }

    public int YearId { get; set; }

    public decimal AdmissionFee { get; set; }

    public virtual ClassTable Class { get; set; } = null!;

    public virtual AcademicYearTable Year { get; set; } = null!;
}

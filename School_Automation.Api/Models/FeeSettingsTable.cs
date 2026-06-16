using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class FeeSettingsTable
{
    public int SettingId { get; set; }

    public decimal FineAmount { get; set; }

    public int? DueDay { get; set; }

    public int YearId { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? SetByAdminId { get; set; }

    public virtual AcademicYearTable Year { get; set; } = null!;
}

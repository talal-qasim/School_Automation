using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class TeacherSalaryStructure
{
    public int StructureId { get; set; }

    public int TeacherId { get; set; }

    public decimal BaseSalary { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public int SetByAdminId { get; set; }

    public DateTime? CreatedOn { get; set; }

    public virtual ICollection<SalaryTable> SalaryTables { get; set; } = new List<SalaryTable>();

    public virtual TeacherTable Teacher { get; set; } = null!;
}

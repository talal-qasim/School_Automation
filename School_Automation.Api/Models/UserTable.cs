using System;
using System.Collections.Generic;

namespace School_Automation.Api.Models;

public partial class UserTable
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public int? ReferenceId { get; set; }

    public DateTime? CreatedOn { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsFirstLogin { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<ExpenseTable> ExpenseTables { get; set; } = new List<ExpenseTable>();

    public virtual ICollection<FeePaymentTable> FeePaymentTables { get; set; } = new List<FeePaymentTable>();

    public virtual ICollection<PromotionTable> PromotionTables { get; set; } = new List<PromotionTable>();

    public virtual ICollection<ResultTable> ResultTables { get; set; } = new List<ResultTable>();

    public virtual ICollection<SalaryTable> SalaryTables { get; set; } = new List<SalaryTable>();

    public virtual ICollection<RoleTable> Roles { get; set; } = new List<RoleTable>();
}

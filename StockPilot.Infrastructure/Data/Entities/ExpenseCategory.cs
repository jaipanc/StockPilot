using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class ExpenseCategory
{
    public long ExpenseCategoryId { get; set; }

    public long? ParentCategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<BusinessExpenseLine> BusinessExpenseLines { get; set; } = new List<BusinessExpenseLine>();

    public virtual ICollection<ExpenseCategory> InverseParentCategory { get; set; } = new List<ExpenseCategory>();

    public virtual ExpenseCategory? ParentCategory { get; set; }
}

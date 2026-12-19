using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_ExpensesByCategory
{
    public long ExpenseCategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public long? ParentCategoryId { get; set; }

    public string? ParentCategoryName { get; set; }

    public int? ExpenseYear { get; set; }

    public int? ExpenseMonth { get; set; }

    public long? ExpenseLineCount { get; set; }

    public decimal? GrossExpenseAmount { get; set; }

    public decimal? TotalDiscount { get; set; }

    public decimal? TotalTax { get; set; }

    public decimal? TotalExpenseAmount { get; set; }
}

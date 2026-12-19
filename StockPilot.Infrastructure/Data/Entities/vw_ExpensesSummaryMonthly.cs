using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_ExpensesSummaryMonthly
{
    public int? ExpenseYear { get; set; }

    public int? ExpenseMonth { get; set; }

    public DateOnly? ExpenseMonthDate { get; set; }

    public int? ExpenseCount { get; set; }

    public long? ExpenseLineCount { get; set; }

    public decimal? GrossExpenseAmount { get; set; }

    public decimal? TotalDiscount { get; set; }

    public decimal? TotalTax { get; set; }

    public decimal? TotalExpenseAmount { get; set; }
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_DashboardExpenseKpi
{
    public long? PostedExpenseCount { get; set; }

    public decimal? AllTimeExpenses { get; set; }

    public decimal? AllTimeExpenseTax { get; set; }

    public decimal? CurrentYearExpenses { get; set; }

    public decimal? NetPaymentsMade { get; set; }

    public decimal? OutstandingExpenseBalance { get; set; }
}

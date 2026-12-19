using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_SalesSummaryMonthly
{
    public int? SalesYear { get; set; }

    public int? SalesMonth { get; set; }

    public DateOnly? SalesMonthDate { get; set; }

    public int? SaleCount { get; set; }

    public long? ItemsSold { get; set; }

    public decimal? GrossSellingAmount { get; set; }

    public decimal? TotalDiscount { get; set; }

    public decimal? TotalTax { get; set; }

    public decimal? TotalSalesRevenue { get; set; }
}

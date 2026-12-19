using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_GrossProfitMonthly
{
    public int? SalesYear { get; set; }

    public int? SalesMonth { get; set; }

    public DateOnly? SalesMonthDate { get; set; }

    public long? ItemsSold { get; set; }

    public decimal? NetSalesBeforeTax { get; set; }

    public decimal? KnownCostOfGoodsSold { get; set; }

    public int? ItemsWithPendingCost { get; set; }

    public int? ItemsWithNoApplicableCost { get; set; }

    public decimal? KnownGrossProfit { get; set; }
}

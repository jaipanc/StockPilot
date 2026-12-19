using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_DashboardSalesKpi
{
    public int? TotalPostedSales { get; set; }

    public long? TotalItemsSold { get; set; }

    public decimal? AllTimeSalesBeforeTax { get; set; }

    public decimal? AllTimeSalesTax { get; set; }

    public decimal? AllTimeSalesIncludingTax { get; set; }

    public decimal? AverageSellingPrice { get; set; }

    public decimal? CurrentYearSalesBeforeTax { get; set; }

    public int? CurrentYearItemsSold { get; set; }

    public decimal? AllTimeNetRefunds { get; set; }

    public decimal? CurrentYearNetRefunds { get; set; }
}

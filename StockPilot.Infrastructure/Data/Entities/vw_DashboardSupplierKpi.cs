using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_DashboardSupplierKpi
{
    public long? TotalSupplierCredits { get; set; }

    public int? OutstandingCreditCount { get; set; }

    public decimal? AvailableSupplierCredit { get; set; }

    public long? OutstandingSupplierReturns { get; set; }

    public decimal? TotalExpectedSettlement { get; set; }

    public decimal? TotalActualSettlement { get; set; }

    public decimal? RemainingSupplierSettlement { get; set; }
}

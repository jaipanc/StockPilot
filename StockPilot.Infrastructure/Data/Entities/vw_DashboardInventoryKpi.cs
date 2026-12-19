using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_DashboardInventoryKpi
{
    public long? TotalInventoryItems { get; set; }

    public int? AvailableItems { get; set; }

    public int? ReservedItems { get; set; }

    public int? ItemsUnderRepair { get; set; }

    public int? ReturnedItems { get; set; }

    public int? ReadyForSaleItems { get; set; }

    public int? ItemsOlderThan90Days { get; set; }

    public int? ItemsOlderThan180Days { get; set; }

    public int? ItemsWithPendingCost { get; set; }

    public decimal? KnownAcquisitionCost { get; set; }

    public int? ItemsWithNoApplicableCost { get; set; }
}

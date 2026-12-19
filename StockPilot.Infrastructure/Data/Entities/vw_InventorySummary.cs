using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_InventorySummary
{
    public string InventoryStatus { get; set; } = null!;

    public string ItemCondition { get; set; } = null!;

    public string WorkflowStage { get; set; } = null!;

    public string AcquisitionCostStatus { get; set; } = null!;

    public long? ItemCount { get; set; }

    public decimal? KnownAcquisitionCost { get; set; }

    public int? PendingCostCount { get; set; }

    public int? NotApplicableCostCount { get; set; }
}

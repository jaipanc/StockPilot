using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_InventoryAgeing
{
    public long InventoryItemId { get; set; }

    public string ItemCondition { get; set; } = null!;

    public string InventoryStatus { get; set; } = null!;

    public string WorkflowStage { get; set; } = null!;

    public DateOnly? InventoryStartDate { get; set; }

    public int? DaysInInventory { get; set; }

    public string AgeCategory { get; set; } = null!;

    public decimal? AcquisitionCost { get; set; }

    public string AcquisitionCostStatus { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryWorkflowHistory
{
    public long InventoryWorkflowHistoryId { get; set; }

    public long InventoryItemId { get; set; }

    public string? PreviousStage { get; set; }

    public string NewStage { get; set; } = null!;

    public DateTime ChangedAtUtc { get; set; }

    public string? Reason { get; set; }

    public string? Remarks { get; set; }

    public virtual InventoryItem InventoryItem { get; set; } = null!;
}

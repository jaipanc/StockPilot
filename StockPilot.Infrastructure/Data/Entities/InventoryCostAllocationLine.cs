using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryCostAllocationLine
{
    public long InventoryCostAllocationLineId { get; set; }

    public long InventoryCostAllocationId { get; set; }

    public long RecoveredInventoryItemId { get; set; }

    public decimal AllocatedAmount { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public long? ReversesAllocationLineId { get; set; }

    public virtual InventoryCostAllocation InventoryCostAllocation { get; set; } = null!;

    public virtual InventoryCostAllocationLine? InverseReversesAllocationLine { get; set; }

    public virtual InventoryItem RecoveredInventoryItem { get; set; } = null!;

    public virtual InventoryCostAllocationLine? ReversesAllocationLine { get; set; }
}

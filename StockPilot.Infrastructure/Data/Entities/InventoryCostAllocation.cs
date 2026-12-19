using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryCostAllocation
{
    public long InventoryCostAllocationId { get; set; }

    public long SourceInventoryItemId { get; set; }

    public DateOnly AllocationDate { get; set; }

    public string AllocationStatus { get; set; } = null!;

    public decimal TotalAllocatedAmount { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public long? ReversesAllocationId { get; set; }

    public virtual ICollection<InventoryCostAllocationLine> InventoryCostAllocationLines { get; set; } = new List<InventoryCostAllocationLine>();

    public virtual InventoryCostAllocation? InverseReversesAllocation { get; set; }

    public virtual InventoryCostAllocation? ReversesAllocation { get; set; }

    public virtual InventoryItem SourceInventoryItem { get; set; } = null!;
}

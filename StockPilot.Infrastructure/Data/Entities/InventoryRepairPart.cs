using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryRepairPart
{
    public long InventoryRepairPartId { get; set; }

    public long InventoryRepairId { get; set; }

    public long PartInventoryItemId { get; set; }

    public decimal? PartCostAtUse { get; set; }

    public long? ReversesRepairPartId { get; set; }

    public DateTime UsedAtUtc { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual InventoryRepair InventoryRepair { get; set; } = null!;

    public virtual InventoryRepairPart? InverseReversesRepairPart { get; set; }

    public virtual InventoryItem PartInventoryItem { get; set; } = null!;

    public virtual InventoryRepairPart? ReversesRepairPart { get; set; }
}

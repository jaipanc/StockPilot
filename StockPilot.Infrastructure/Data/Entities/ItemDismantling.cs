using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class ItemDismantling
{
    public long ItemDismantlingId { get; set; }

    public long SourceInventoryItemId { get; set; }

    public DateOnly DismantlingDate { get; set; }

    public string? DismantlingReason { get; set; }

    public string DismantlingStatus { get; set; } = null!;

    public decimal LabourCost { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<DismantledComponent> DismantledComponents { get; set; } = new List<DismantledComponent>();

    public virtual InventoryItem SourceInventoryItem { get; set; } = null!;
}

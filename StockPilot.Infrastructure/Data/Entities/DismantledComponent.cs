using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class DismantledComponent
{
    public long DismantledComponentId { get; set; }

    public long ItemDismantlingId { get; set; }

    public long RecoveredInventoryItemId { get; set; }

    public string ComponentName { get; set; } = null!;

    public string? ComponentCategory { get; set; }

    public string ComponentCondition { get; set; } = null!;

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ItemDismantling ItemDismantling { get; set; } = null!;

    public virtual InventoryItem RecoveredInventoryItem { get; set; } = null!;
}

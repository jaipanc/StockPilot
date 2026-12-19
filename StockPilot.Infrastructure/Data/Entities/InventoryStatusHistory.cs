using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryStatusHistory
{
    public long InventoryStatusHistoryId { get; set; }

    public long InventoryItemId { get; set; }

    public string? PreviousStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public DateTime ChangedAtUtc { get; set; }

    public string? Reason { get; set; }

    public virtual InventoryItem InventoryItem { get; set; } = null!;
}

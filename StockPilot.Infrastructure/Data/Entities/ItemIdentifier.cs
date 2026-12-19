using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class ItemIdentifier
{
    public long ItemIdentifierId { get; set; }

    public long InventoryItemId { get; set; }

    public string IdentifierType { get; set; } = null!;

    public string IdentifierValue { get; set; } = null!;

    public bool IsPrimary { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public virtual InventoryItem InventoryItem { get; set; } = null!;
}

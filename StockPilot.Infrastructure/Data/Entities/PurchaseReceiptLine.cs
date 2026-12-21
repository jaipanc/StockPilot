using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class PurchaseReceiptLine
{
    public long PurchaseReceiptLineId { get; set; }

    public long PurchaseReceiptId { get; set; }

    public long PurchaseLineId { get; set; }

    public int QuantityReceived { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public virtual PurchaseLine PurchaseLine { get; set; } = null!;

    public virtual PurchaseReceipt PurchaseReceipt { get; set; } = null!;
}

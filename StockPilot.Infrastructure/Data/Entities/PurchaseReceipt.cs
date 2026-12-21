using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class PurchaseReceipt
{
    public long PurchaseReceiptId { get; set; }

    public long PurchaseBatchId { get; set; }

    public string? ReceiptNumber { get; set; }

    public DateOnly ReceivedDate { get; set; }

    public string? SupplierReference { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public virtual PurchaseBatch PurchaseBatch { get; set; } = null!;

    public virtual ICollection<PurchaseReceiptLine> PurchaseReceiptLines { get; set; } = new List<PurchaseReceiptLine>();
}

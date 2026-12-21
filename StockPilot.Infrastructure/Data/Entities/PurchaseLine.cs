using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class PurchaseLine
{
    public long PurchaseLineId { get; set; }

    public long PurchaseBatchId { get; set; }

    public int LineNumber { get; set; }

    public long? ProductModelId { get; set; }

    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public int ReceivedQuantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal DiscountAmount { get; set; }

    public long? TaxCodeId { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal? LineTotal { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public virtual ProductModel? ProductModel { get; set; }

    public virtual PurchaseBatch PurchaseBatch { get; set; } = null!;

    public virtual ICollection<PurchaseReceiptLine> PurchaseReceiptLines { get; set; } = new List<PurchaseReceiptLine>();

    public virtual TaxCode? TaxCode { get; set; }
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class PurchaseBatch
{
    public long PurchaseBatchId { get; set; }

    public string? BatchNumber { get; set; }

    public long? SupplierPartyId { get; set; }

    public DateOnly PurchaseDate { get; set; }

    public string BatchStatus { get; set; } = null!;

    public string? Source { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public virtual ICollection<PurchaseLine> PurchaseLines { get; set; } = new List<PurchaseLine>();

    public virtual ICollection<PurchaseReceipt> PurchaseReceipts { get; set; } = new List<PurchaseReceipt>();

    public virtual ICollection<SupplierCreditApplication> SupplierCreditApplications { get; set; } = new List<SupplierCreditApplication>();

    public virtual Party? SupplierParty { get; set; }
}

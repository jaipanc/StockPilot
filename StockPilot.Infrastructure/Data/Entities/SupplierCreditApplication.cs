using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SupplierCreditApplication
{
    public long SupplierCreditApplicationId { get; set; }

    public long SupplierCreditId { get; set; }

    public long PurchaseBatchId { get; set; }

    public DateOnly ApplicationDate { get; set; }

    public decimal AppliedAmount { get; set; }

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual PurchaseBatch PurchaseBatch { get; set; } = null!;

    public virtual SupplierCredit SupplierCredit { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SupplierRefund
{
    public long SupplierRefundId { get; set; }

    public long SupplierReturnId { get; set; }

    public long SupplierPartyId { get; set; }

    public long PaymentAccountId { get; set; }

    public DateOnly RefundDate { get; set; }

    public decimal RefundAmount { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual PaymentAccount PaymentAccount { get; set; } = null!;

    public virtual Party SupplierParty { get; set; } = null!;

    public virtual SupplierReturn SupplierReturn { get; set; } = null!;

    public virtual ICollection<SupplierReturnSettlementAllocation> SupplierReturnSettlementAllocations { get; set; } = new List<SupplierReturnSettlementAllocation>();
}

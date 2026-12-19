using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SupplierReturnSettlementAllocation
{
    public long SupplierReturnSettlementAllocationId { get; set; }

    public long SupplierReturnLineId { get; set; }

    public string SettlementType { get; set; } = null!;

    public long? SupplierRefundId { get; set; }

    public long? SupplierCreditId { get; set; }

    public decimal AllocatedAmount { get; set; }

    public DateOnly AllocationDate { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual SupplierCredit? SupplierCredit { get; set; }

    public virtual SupplierRefund? SupplierRefund { get; set; }

    public virtual SupplierReturnLine SupplierReturnLine { get; set; } = null!;
}

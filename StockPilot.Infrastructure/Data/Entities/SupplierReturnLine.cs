using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SupplierReturnLine
{
    public long SupplierReturnLineId { get; set; }

    public long SupplierReturnId { get; set; }

    public long InventoryItemId { get; set; }

    public decimal ExpectedRefundAmount { get; set; }

    public decimal ActualRefundAmount { get; set; }

    public decimal ExpectedCreditAmount { get; set; }

    public decimal ActualCreditAmount { get; set; }

    public string? ReturnReason { get; set; }

    public string LineStatus { get; set; } = null!;

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual InventoryItem InventoryItem { get; set; } = null!;

    public virtual SupplierReturn SupplierReturn { get; set; } = null!;

    public virtual ICollection<SupplierReturnSettlementAllocation> SupplierReturnSettlementAllocations { get; set; } = new List<SupplierReturnSettlementAllocation>();
}

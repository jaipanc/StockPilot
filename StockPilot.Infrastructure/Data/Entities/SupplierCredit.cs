using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SupplierCredit
{
    public long SupplierCreditId { get; set; }

    public long SupplierPartyId { get; set; }

    public long? SupplierReturnId { get; set; }

    public string? CreditNumber { get; set; }

    public DateOnly IssueDate { get; set; }

    public decimal OriginalAmount { get; set; }

    public string CreditStatus { get; set; } = null!;

    public DateOnly? ExpiryDate { get; set; }

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<SupplierCreditApplication> SupplierCreditApplications { get; set; } = new List<SupplierCreditApplication>();

    public virtual Party SupplierParty { get; set; } = null!;

    public virtual SupplierReturn? SupplierReturn { get; set; }

    public virtual ICollection<SupplierReturnSettlementAllocation> SupplierReturnSettlementAllocations { get; set; } = new List<SupplierReturnSettlementAllocation>();
}

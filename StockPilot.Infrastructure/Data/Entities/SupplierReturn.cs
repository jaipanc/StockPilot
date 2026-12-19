using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SupplierReturn
{
    public long SupplierReturnId { get; set; }

    public string? ReturnNumber { get; set; }

    public long SupplierPartyId { get; set; }

    public DateOnly ReturnDate { get; set; }

    public string ReturnStatus { get; set; } = null!;

    public string? ReturnReason { get; set; }

    public string? SupplierReferenceNumber { get; set; }

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<SupplierCredit> SupplierCredits { get; set; } = new List<SupplierCredit>();

    public virtual Party SupplierParty { get; set; } = null!;

    public virtual ICollection<SupplierRefund> SupplierRefunds { get; set; } = new List<SupplierRefund>();

    public virtual ICollection<SupplierReturnLine> SupplierReturnLines { get; set; } = new List<SupplierReturnLine>();
}

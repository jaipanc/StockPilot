using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_SupplierCreditBalance
{
    public long SupplierCreditId { get; set; }

    public string? CreditNumber { get; set; }

    public long SupplierPartyId { get; set; }

    public string SupplierName { get; set; } = null!;

    public DateOnly IssueDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public string CreditStatus { get; set; } = null!;

    public decimal OriginalAmount { get; set; }

    public decimal? AppliedAmount { get; set; }

    public decimal? RemainingCredit { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_SupplierReturnSummary
{
    public long SupplierReturnId { get; set; }

    public string? ReturnNumber { get; set; }

    public long SupplierPartyId { get; set; }

    public string SupplierName { get; set; } = null!;

    public DateOnly ReturnDate { get; set; }

    public string ReturnStatus { get; set; } = null!;

    public long? ReturnedItemCount { get; set; }

    public decimal? ExpectedRefund { get; set; }

    public decimal? ExpectedCredit { get; set; }

    public decimal? ActualRefund { get; set; }

    public decimal? ActualCredit { get; set; }

    public decimal? TotalExpectedSettlement { get; set; }

    public decimal? TotalActualSettlement { get; set; }

    public decimal? RemainingSettlement { get; set; }
}

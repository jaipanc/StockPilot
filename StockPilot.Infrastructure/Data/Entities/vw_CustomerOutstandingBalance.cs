using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_CustomerOutstandingBalance
{
    public long SaleId { get; set; }

    public string? SaleNumber { get; set; }

    public DateOnly SaleDate { get; set; }

    public long? BuyerPartyId { get; set; }

    public string? BuyerName { get; set; }

    public decimal? SaleTotal { get; set; }

    public decimal? OriginalPayments { get; set; }

    public decimal? ReversedPayments { get; set; }

    public decimal? NetPaymentsReceived { get; set; }

    public decimal? OutstandingBalance { get; set; }
}

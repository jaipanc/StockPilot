using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_CustomerRefundsMonthly
{
    public int? RefundYear { get; set; }

    public int? RefundMonth { get; set; }

    public DateOnly? RefundMonthDate { get; set; }

    public long? RefundTransactionCount { get; set; }

    public decimal? OriginalRefundAmount { get; set; }

    public decimal? ReversedRefundAmount { get; set; }

    public decimal? NetRefundAmount { get; set; }
}

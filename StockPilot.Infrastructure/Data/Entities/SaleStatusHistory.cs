using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SaleStatusHistory
{
    public long SaleStatusHistoryId { get; set; }

    public long SaleId { get; set; }

    public string? PreviousStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public DateTime ChangedAtUtc { get; set; }

    public string? Reason { get; set; }

    public virtual Sale Sale { get; set; } = null!;
}

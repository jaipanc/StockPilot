using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class CustomerReturnStatusHistory
{
    public long CustomerReturnStatusHistoryId { get; set; }

    public long CustomerReturnId { get; set; }

    public string? PreviousStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public DateTime ChangedAtUtc { get; set; }

    public string? Reason { get; set; }

    public virtual CustomerReturn CustomerReturn { get; set; } = null!;
}

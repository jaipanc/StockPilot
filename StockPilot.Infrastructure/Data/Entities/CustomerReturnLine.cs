using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class CustomerReturnLine
{
    public long CustomerReturnLineId { get; set; }

    public long CustomerReturnId { get; set; }

    public long SaleLineId { get; set; }

    public string LineStatus { get; set; } = null!;

    public string? ReturnedCondition { get; set; }

    public string ReturnDisposition { get; set; } = null!;

    public string? Reason { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual CustomerReturn CustomerReturn { get; set; } = null!;

    public virtual SaleLine SaleLine { get; set; } = null!;
}

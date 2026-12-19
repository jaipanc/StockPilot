using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class CustomerReturn
{
    public long CustomerReturnId { get; set; }

    public string? ReturnNumber { get; set; }

    public long SaleId { get; set; }

    public DateOnly ReturnDate { get; set; }

    public string ReturnStatus { get; set; } = null!;

    public string? ReturnReason { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<CustomerRefund> CustomerRefunds { get; set; } = new List<CustomerRefund>();

    public virtual ICollection<CustomerReturnLine> CustomerReturnLines { get; set; } = new List<CustomerReturnLine>();

    public virtual ICollection<CustomerReturnStatusHistory> CustomerReturnStatusHistories { get; set; } = new List<CustomerReturnStatusHistory>();

    public virtual Sale Sale { get; set; } = null!;
}

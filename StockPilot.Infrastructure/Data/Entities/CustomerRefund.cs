using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class CustomerRefund
{
    public long CustomerRefundId { get; set; }

    public long CustomerReturnId { get; set; }

    public long PaymentAccountId { get; set; }

    public long PaymentMethodId { get; set; }

    public DateOnly RefundDate { get; set; }

    public decimal RefundAmount { get; set; }

    public string? ReferenceNumber { get; set; }

    public long? ReversesCustomerRefundId { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual CustomerReturn CustomerReturn { get; set; } = null!;

    public virtual CustomerRefund? InverseReversesCustomerRefund { get; set; }

    public virtual PaymentAccount PaymentAccount { get; set; } = null!;

    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    public virtual CustomerRefund? ReversesCustomerRefund { get; set; }
}

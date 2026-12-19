using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SalePayment
{
    public long SalePaymentId { get; set; }

    public long SaleId { get; set; }

    public long PaymentAccountId { get; set; }

    public long PaymentMethodId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? ReferenceNumber { get; set; }

    public long? ReversesSalePaymentId { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual SalePayment? InverseReversesSalePayment { get; set; }

    public virtual PaymentAccount PaymentAccount { get; set; } = null!;

    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    public virtual SalePayment? ReversesSalePayment { get; set; }

    public virtual Sale Sale { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class BusinessExpensePayment
{
    public long BusinessExpensePaymentId { get; set; }

    public long BusinessExpenseId { get; set; }

    public long PaymentAccountId { get; set; }

    public long PaymentMethodId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? ReferenceNumber { get; set; }

    public long? ReversesExpensePaymentId { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual BusinessExpense BusinessExpense { get; set; } = null!;

    public virtual BusinessExpensePayment? InverseReversesExpensePayment { get; set; }

    public virtual PaymentAccount PaymentAccount { get; set; } = null!;

    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    public virtual BusinessExpensePayment? ReversesExpensePayment { get; set; }
}

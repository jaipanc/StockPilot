using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class BusinessExpense
{
    public long BusinessExpenseId { get; set; }

    public string? ExpenseNumber { get; set; }

    public DateOnly ExpenseDate { get; set; }

    public long? VendorPartyId { get; set; }

    public string? ReferenceNumber { get; set; }

    public string ExpenseStatus { get; set; } = null!;

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<BusinessExpenseLine> BusinessExpenseLines { get; set; } = new List<BusinessExpenseLine>();

    public virtual ICollection<BusinessExpensePayment> BusinessExpensePayments { get; set; } = new List<BusinessExpensePayment>();

    public virtual Party? VendorParty { get; set; }
}

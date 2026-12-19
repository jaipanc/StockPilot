using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class BusinessExpenseLine
{
    public long BusinessExpenseLineId { get; set; }

    public long BusinessExpenseId { get; set; }

    public long ExpenseCategoryId { get; set; }

    public long? InventoryRepairId { get; set; }

    public string Description { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal DiscountAmount { get; set; }

    public long? TaxCodeId { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal? LineTotal { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual BusinessExpense BusinessExpense { get; set; } = null!;

    public virtual ExpenseCategory ExpenseCategory { get; set; } = null!;

    public virtual InventoryRepair? InventoryRepair { get; set; }

    public virtual TaxCode? TaxCode { get; set; }
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class TaxCode
{
    public long TaxCodeId { get; set; }

    public string TaxCode1 { get; set; } = null!;

    public string TaxName { get; set; } = null!;

    public decimal TaxRate { get; set; }

    public DateOnly? EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<BusinessExpenseLine> BusinessExpenseLines { get; set; } = new List<BusinessExpenseLine>();

    public virtual ICollection<PurchaseLine> PurchaseLines { get; set; } = new List<PurchaseLine>();

    public virtual ICollection<SaleLine> SaleLines { get; set; } = new List<SaleLine>();
}

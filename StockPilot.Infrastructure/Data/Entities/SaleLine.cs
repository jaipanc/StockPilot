using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class SaleLine
{
    public long SaleLineId { get; set; }

    public long SaleId { get; set; }

    public long InventoryItemId { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public long? TaxCodeId { get; set; }

    public decimal? TaxRateApplied { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal? LineTotal { get; set; }

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public decimal? CostOfGoodsSoldAtSale { get; set; }

    public string CostOfGoodsSoldStatus { get; set; } = null!;

    public virtual ICollection<CustomerReturnLine> CustomerReturnLines { get; set; } = new List<CustomerReturnLine>();

    public virtual InventoryItem InventoryItem { get; set; } = null!;

    public virtual Sale Sale { get; set; } = null!;

    public virtual TaxCode? TaxCode { get; set; }
}

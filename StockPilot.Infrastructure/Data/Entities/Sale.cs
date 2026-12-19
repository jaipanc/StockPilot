using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class Sale
{
    public long SaleId { get; set; }

    public string? SaleNumber { get; set; }

    public long? BuyerPartyId { get; set; }

    public DateOnly SaleDate { get; set; }

    public string SaleStatus { get; set; } = null!;

    public string CurrencyCode { get; set; } = null!;

    public string? ReferenceNumber { get; set; }

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual Party? BuyerParty { get; set; }

    public virtual ICollection<CustomerReturn> CustomerReturns { get; set; } = new List<CustomerReturn>();

    public virtual ICollection<SaleLine> SaleLines { get; set; } = new List<SaleLine>();

    public virtual ICollection<SalePayment> SalePayments { get; set; } = new List<SalePayment>();

    public virtual ICollection<SaleStatusHistory> SaleStatusHistories { get; set; } = new List<SaleStatusHistory>();
}

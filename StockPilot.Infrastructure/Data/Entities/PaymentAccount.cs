using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class PaymentAccount
{
    public long PaymentAccountId { get; set; }

    public string AccountName { get; set; } = null!;

    public string AccountType { get; set; } = null!;

    public string? InstitutionName { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<BusinessExpensePayment> BusinessExpensePayments { get; set; } = new List<BusinessExpensePayment>();

    public virtual ICollection<CustomerRefund> CustomerRefunds { get; set; } = new List<CustomerRefund>();

    public virtual ICollection<SalePayment> SalePayments { get; set; } = new List<SalePayment>();

    public virtual ICollection<SupplierRefund> SupplierRefunds { get; set; } = new List<SupplierRefund>();
}

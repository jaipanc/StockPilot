using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class PaymentMethod
{
    public long PaymentMethodId { get; set; }

    public string MethodName { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<BusinessExpensePayment> BusinessExpensePayments { get; set; } = new List<BusinessExpensePayment>();

    public virtual ICollection<CustomerRefund> CustomerRefunds { get; set; } = new List<CustomerRefund>();

    public virtual ICollection<SalePayment> SalePayments { get; set; } = new List<SalePayment>();
}

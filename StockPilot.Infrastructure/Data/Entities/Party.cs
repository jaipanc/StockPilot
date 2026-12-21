using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class Party
{
    public long PartyId { get; set; }

    public string PartyType { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string? CompanyName { get; set; }

    public string? ContactName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public string? Province { get; set; }

    public string? PostalCode { get; set; }

    public string? CountryCode { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<BusinessExpense> BusinessExpenses { get; set; } = new List<BusinessExpense>();

    public virtual ICollection<InventoryRepairWorkLog> InventoryRepairWorkLogs { get; set; } = new List<InventoryRepairWorkLog>();

    public virtual ICollection<InventoryRepair> InventoryRepairs { get; set; } = new List<InventoryRepair>();

    public virtual ICollection<PurchaseBatch> PurchaseBatches { get; set; } = new List<PurchaseBatch>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual ICollection<SupplierCredit> SupplierCredits { get; set; } = new List<SupplierCredit>();

    public virtual ICollection<SupplierRefund> SupplierRefunds { get; set; } = new List<SupplierRefund>();

    public virtual ICollection<SupplierReturn> SupplierReturns { get; set; } = new List<SupplierReturn>();

    public virtual ICollection<PartyRole> RoleCodes { get; set; } = new List<PartyRole>();
}

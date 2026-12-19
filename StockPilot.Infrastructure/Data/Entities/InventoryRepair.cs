using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryRepair
{
    public long InventoryRepairId { get; set; }

    public long InventoryItemId { get; set; }

    public string? RepairNumber { get; set; }

    public string RepairType { get; set; } = null!;

    public string RepairStatus { get; set; } = null!;

    public long? ServiceProviderPartyId { get; set; }

    public DateOnly OpenedDate { get; set; }

    public DateOnly? CompletedDate { get; set; }

    public string? ReportedIssue { get; set; }

    public string? Diagnosis { get; set; }

    public string? Resolution { get; set; }

    public string? ExternalReferenceNumber { get; set; }

    public string? Remarks { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<BusinessExpenseLine> BusinessExpenseLines { get; set; } = new List<BusinessExpenseLine>();

    public virtual InventoryItem InventoryItem { get; set; } = null!;

    public virtual ICollection<InventoryRepairPart> InventoryRepairParts { get; set; } = new List<InventoryRepairPart>();

    public virtual ICollection<InventoryRepairWorkLog> InventoryRepairWorkLogs { get; set; } = new List<InventoryRepairWorkLog>();

    public virtual Party? ServiceProviderParty { get; set; }
}

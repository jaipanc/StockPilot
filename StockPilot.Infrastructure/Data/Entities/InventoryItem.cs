using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryItem
{
    public long InventoryItemId { get; set; }

    public long? PurchaseLineId { get; set; }

    public string ItemCondition { get; set; } = null!;

    public string InventoryStatus { get; set; } = null!;

    public decimal? AcquisitionCost { get; set; }

    public DateOnly? ReceivedDate { get; set; }

    public string? InternalAssetTag { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public string AcquisitionCostStatus { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public string WorkflowStage { get; set; } = null!;

    public long? PurchaseReceiptLineId { get; set; }

    public virtual DismantledComponent? DismantledComponent { get; set; }

    public virtual ICollection<InventoryCostAllocationLine> InventoryCostAllocationLines { get; set; } = new List<InventoryCostAllocationLine>();

    public virtual ICollection<InventoryCostAllocation> InventoryCostAllocations { get; set; } = new List<InventoryCostAllocation>();

    public virtual ICollection<InventoryInspection> InventoryInspections { get; set; } = new List<InventoryInspection>();

    public virtual ICollection<InventoryItemAttachment> InventoryItemAttachments { get; set; } = new List<InventoryItemAttachment>();

    public virtual InventoryRepairPart? InventoryRepairPart { get; set; }

    public virtual ICollection<InventoryRepair> InventoryRepairs { get; set; } = new List<InventoryRepair>();

    public virtual ICollection<InventoryStatusHistory> InventoryStatusHistories { get; set; } = new List<InventoryStatusHistory>();

    public virtual ICollection<InventoryWorkflowHistory> InventoryWorkflowHistories { get; set; } = new List<InventoryWorkflowHistory>();

    public virtual ICollection<ItemDismantling> ItemDismantlings { get; set; } = new List<ItemDismantling>();

    public virtual ItemIdentifier? ItemIdentifier { get; set; }

    public virtual PurchaseLine? PurchaseLine { get; set; }

    public virtual PurchaseReceiptLine? PurchaseReceiptLine { get; set; }

    public virtual ICollection<SaleLine> SaleLines { get; set; } = new List<SaleLine>();

    public virtual ICollection<SupplierReturnLine> SupplierReturnLines { get; set; } = new List<SupplierReturnLine>();
}

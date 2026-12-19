using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryInspection
{
    public long InventoryInspectionId { get; set; }

    public long InventoryItemId { get; set; }

    public DateTime InspectionDate { get; set; }

    public string InspectionType { get; set; } = null!;

    public string InspectionResult { get; set; } = null!;

    public string? PhysicalCondition { get; set; }

    public string? FunctionalCondition { get; set; }

    public decimal? BatteryHealthPercent { get; set; }

    public string? Defects { get; set; }

    public string? Observations { get; set; }

    public string? RecommendedAction { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual ICollection<InspectionChecklistResult> InspectionChecklistResults { get; set; } = new List<InspectionChecklistResult>();

    public virtual InventoryItem InventoryItem { get; set; } = null!;

    public virtual ICollection<InventoryItemAttachment> InventoryItemAttachments { get; set; } = new List<InventoryItemAttachment>();
}

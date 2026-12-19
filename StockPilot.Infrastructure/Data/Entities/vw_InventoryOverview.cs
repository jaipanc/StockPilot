using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_InventoryOverview
{
    public long InventoryItemId { get; set; }

    public string? ItemName { get; set; }

    public string? BrandName { get; set; }

    public string ItemCondition { get; set; } = null!;

    public string InventoryStatus { get; set; } = null!;

    public string WorkflowStage { get; set; } = null!;

    public decimal? AcquisitionCost { get; set; }

    public string AcquisitionCostStatus { get; set; } = null!;

    public DateOnly? ReceivedDate { get; set; }

    public string? PrimaryIdentifierType { get; set; }

    public string? PrimaryIdentifier { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public string InventoryOrigin { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }
}

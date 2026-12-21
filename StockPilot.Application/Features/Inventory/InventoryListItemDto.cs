namespace StockPilot.Application.Features.Inventory;

public class InventoryListItemDto
{
    public long InventoryItemId { get; set; }

    public string? PrimaryIdentifier { get; set; }

    public string? IdentifierType { get; set; }

    public string? ItemName { get; set; }

    public string? BrandName { get; set; }

    public string ItemCondition { get; set; } = null!;

    public string InventoryStatus { get; set; } = null!;

    public string WorkflowStage { get; set; } = null!;

    public decimal? AcquisitionCost { get; set; }

    public string AcquisitionCostStatus { get; set; } = null!;

    public DateOnly? ReceivedDate { get; set; }

    public bool HasBeenInspected { get; set; }
}
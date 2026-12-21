namespace StockPilot.Application.Features.Inventory;

public class InventoryDetailsDto
{
    public long InventoryItemId { get; set; }

    public string? ItemName { get; set; }

    public string? BrandName { get; set; }

    public string? ModelNumber { get; set; }

    public string? PurchaseDescription { get; set; }

    public string ItemCondition { get; set; } = null!;

    public string InventoryStatus { get; set; } = null!;

    public string WorkflowStage { get; set; } = null!;

    public decimal? AcquisitionCost { get; set; }

    public string AcquisitionCostStatus { get; set; } = null!;

    public DateOnly? ReceivedDate { get; set; }

    public string? Notes { get; set; }

    public List<InventoryIdentifierDto> Identifiers { get; set; } = new();

    public List<InventoryInspectionHistoryDto> Inspections { get; set; } = new();
}

public class InventoryIdentifierDto
{
    public long ItemIdentifierId { get; set; }

    public string IdentifierType { get; set; } = null!;

    public string IdentifierValue { get; set; } = null!;

    public bool IsPrimary { get; set; }
}

public class InventoryInspectionHistoryDto
{
    public long InventoryInspectionId { get; set; }

    public DateTime InspectionDate { get; set; }

    public string InspectionType { get; set; } = null!;

    public string InspectionResult { get; set; } = null!;

    public string? PhysicalCondition { get; set; }

    public string? FunctionalCondition { get; set; }
}
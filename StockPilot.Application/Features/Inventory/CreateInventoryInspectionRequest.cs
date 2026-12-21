namespace StockPilot.Application.Features.Inventory;

public class CreateInventoryInspectionRequest
{
    public long InventoryItemId { get; set; }

    public DateTime InspectionDate { get; set; } = DateTime.Now;

    public string InspectionType { get; set; } = "Initial";

    public string InspectionResult { get; set; } = "Inconclusive";
    public string NextWorkflowStage { get; set; } = "AwaitingInspection";
    public string ItemCondition { get; set; } = "Uninspected";

    public string? PhysicalCondition { get; set; }

    public string? FunctionalCondition { get; set; }

    public decimal? BatteryHealthPercent { get; set; }

    public string? Defects { get; set; }

    public string? Observations { get; set; }

    public string? RecommendedAction { get; set; }

    public string? Remarks { get; set; }

    public List<CreateInspectionChecklistResultRequest> ChecklistResults { get; set; } = [];
}

public class CreateInspectionChecklistResultRequest
{
    public string CheckCategory { get; set; } = null!;

    public string CheckName { get; set; } = null!;

    public string Result { get; set; } = "NotTested";

    public string? Details { get; set; }
}

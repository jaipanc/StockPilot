namespace StockPilot.Application.Features.Inventory;

public class InventorySummaryDto
{
    public int TotalItems { get; set; }
    public int AvailableItems { get; set; }
    public int ReservedItems { get; set; }
    public int UnderRepairItems { get; set; }
    public int ReadyForSaleItems { get; set; }
}
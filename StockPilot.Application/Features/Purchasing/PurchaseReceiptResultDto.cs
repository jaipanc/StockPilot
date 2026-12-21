namespace StockPilot.Application.Features.Purchasing;

public class PurchaseReceiptResultDto
{
    public long PurchaseReceiptId { get; set; }

    public string? ReceiptNumber { get; set; }

    public long PurchaseBatchId { get; set; }

    public string BatchNumber { get; set; } = null!;

    public DateOnly ReceivedDate { get; set; }

    public string BatchStatus { get; set; } = null!;

    public int TotalUnitsReceived { get; set; }

    public List<PurchaseReceiptResultLineDto> Lines { get; set; } = new();
}

public class PurchaseReceiptResultLineDto
{
    public long PurchaseLineId { get; set; }

    public string Description { get; set; } = null!;

    public int QuantityReceived { get; set; }

    public int TotalReceivedQuantity { get; set; }

    public int RemainingQuantity { get; set; }

    public List<long> InventoryItemIds { get; set; } = new();
}
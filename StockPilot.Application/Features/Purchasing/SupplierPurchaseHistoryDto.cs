namespace StockPilot.Application.Features.Purchasing;

public class SupplierPurchaseHistoryDto
{
    public long PurchaseBatchId { get; set; }

    public string? BatchNumber { get; set; }

    public DateOnly PurchaseDate { get; set; }

    public string BatchStatus { get; set; } = string.Empty;

    public string? Source { get; set; }

    public string? ReferenceNumber { get; set; }

    public int TotalQuantity { get; set; }

    public int ReceivedQuantity { get; set; }

    public decimal PurchaseTotal { get; set; }
}
namespace StockPilot.Application.Features.Purchasing;

public class CreatePurchaseReceiptRequest
{
    public long PurchaseBatchId { get; set; }

    public DateOnly ReceivedDate { get; set; }

    public string? SupplierReference { get; set; }

    public string? Remarks { get; set; }

    public List<CreatePurchaseReceiptLineRequest> Lines { get; set; } = new();
}

public class CreatePurchaseReceiptLineRequest
{
    public long PurchaseLineId { get; set; }

    public int QuantityReceived { get; set; }

    public string? Remarks { get; set; }
}
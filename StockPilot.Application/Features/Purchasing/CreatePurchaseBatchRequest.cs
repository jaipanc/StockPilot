
namespace StockPilot.Application.Features.Purchasing;

public class CreatePurchaseBatchRequest
{
    public long SupplierPartyId { get; set; }

    public DateOnly PurchaseDate { get; set; }

    public string? Source { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Remarks { get; set; }

    public List<CreatePurchaseLineRequest> Lines { get; set; } = [];
}

public class CreatePurchaseLineRequest
{
    public long? ProductModelId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal DiscountAmount { get; set; }

    public long? TaxCodeId { get; set; }

    public string? Remarks { get; set; }
}

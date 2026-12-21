
namespace StockPilot.Application.Features.Purchasing;

public class PurchaseBatchDetailsDto
{
    public long PurchaseBatchId { get; set; }
    public string? BatchNumber { get; set; }
    public DateOnly PurchaseDate { get; set; }
    public string BatchStatus { get; set; } = string.Empty;

    public long? SupplierPartyId { get; set; }
    public string? SupplierName { get; set; }

    public string? Source { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Remarks { get; set; }

    public List<PurchaseBatchLineDto> Lines { get; set; } = [];

    public int TotalQuantity => Lines.Sum(x => x.Quantity);
    public int TotalReceivedQuantity => Lines.Sum(x => x.ReceivedQuantity);
    public decimal PurchaseTotal => Lines.Sum(x => x.LineTotal);
}

public class PurchaseBatchLineDto
{
    public long PurchaseLineId { get; set; }
    public int LineNumber { get; set; }
    public string Description { get; set; } = string.Empty;

    public string? ProductModelName { get; set; }

    public int Quantity { get; set; }
    public int ReceivedQuantity { get; set; }

    public decimal UnitCost { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }

    public string? Remarks { get; set; }
}

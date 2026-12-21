
namespace StockPilot.Application.Features.Purchasing;

public class PurchaseTaxCodeDto
{
    public long TaxCodeId { get; set; }
    public string TaxCode { get; set; } = string.Empty;
    public string TaxName { get; set; } = string.Empty;
    public decimal TaxRate { get; set; }
}

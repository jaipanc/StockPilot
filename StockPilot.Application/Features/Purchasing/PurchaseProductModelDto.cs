
namespace StockPilot.Application.Features.Purchasing;

public class PurchaseProductModelDto
{
    public long ProductModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string? ModelNumber { get; set; }
    public string? BrandName { get; set; }
    public string? CategoryName { get; set; }
}

namespace StockPilot.Application.Features.Purchasing;

public class SupplierListDto
{
    public long PartyId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string PartyType { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? City { get; set; }
    public string? Province { get; set; }
    public bool IsActive { get; set; }
    public string? CompanyName { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? PostalCode { get; set; }
    public string? CountryCode { get; set; }
    public string? Notes { get; set; }
}
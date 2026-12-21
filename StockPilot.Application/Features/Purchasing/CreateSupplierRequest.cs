using System.ComponentModel.DataAnnotations;

namespace StockPilot.Application.Features.Purchasing;

public class CreateSupplierRequest
{
    [Required]
    [StringLength(200)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    public string PartyType { get; set; } = "Business";

    [StringLength(200)]
    public string? CompanyName { get; set; }

    [StringLength(200)]
    public string? ContactName { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [EmailAddress]
    [StringLength(254)]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? AddressLine1 { get; set; }

    [StringLength(200)]
    public string? AddressLine2 { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? Province { get; set; }

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(2)]
    public string? CountryCode { get; set; } = "CA";

    [StringLength(2000)]
    public string? Notes { get; set; }
}
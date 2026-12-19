using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_PopularModel
{
    public long ProductModelId { get; set; }

    public string ModelName { get; set; } = null!;

    public string? ModelNumber { get; set; }

    public long? BrandId { get; set; }

    public string? BrandName { get; set; }

    public long? ItemsSold { get; set; }

    public decimal? NetSalesBeforeTax { get; set; }

    public decimal? AverageSellingPrice { get; set; }

    public DateOnly? FirstSaleDate { get; set; }

    public DateOnly? MostRecentSaleDate { get; set; }
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_ModelInventoryPerformance
{
    public long ProductModelId { get; set; }

    public string ModelName { get; set; } = null!;

    public string? ModelNumber { get; set; }

    public string? BrandName { get; set; }

    public long? TotalPurchasedItems { get; set; }

    public long? TotalSoldItems { get; set; }

    public int? CurrentStockItems { get; set; }

    public decimal? AverageSellingPrice { get; set; }

    public decimal? AverageDaysToSell { get; set; }
}

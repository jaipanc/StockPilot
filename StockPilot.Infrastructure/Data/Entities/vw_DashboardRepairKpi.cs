using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_DashboardRepairKpi
{
    public long? TotalRepairs { get; set; }

    public int? ActiveRepairs { get; set; }

    public int? CompletedRepairs { get; set; }

    public int? UnrepairableRepairs { get; set; }

    public int? TotalLabourMinutes { get; set; }

    public decimal? TotalLabourHours { get; set; }

    public decimal? TotalPartsCost { get; set; }

    public decimal? TotalExternalRepairExpenses { get; set; }

    public decimal? TotalKnownRepairCosts { get; set; }
}

using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_InventoryRepairSummary
{
    public long InventoryRepairId { get; set; }

    public string? RepairNumber { get; set; }

    public long InventoryItemId { get; set; }

    public string RepairType { get; set; } = null!;

    public string RepairStatus { get; set; } = null!;

    public DateOnly OpenedDate { get; set; }

    public DateOnly? CompletedDate { get; set; }

    public long? ServiceProviderPartyId { get; set; }

    public int? TotalLabourMinutes { get; set; }

    public decimal? PartsCost { get; set; }

    public decimal? ExternalRepairExpenses { get; set; }

    public decimal? TotalKnownRepairCost { get; set; }

    public int? PartsWithUnknownCost { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}

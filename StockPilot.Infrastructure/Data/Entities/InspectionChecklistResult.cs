using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InspectionChecklistResult
{
    public long InspectionChecklistResultId { get; set; }

    public long InventoryInspectionId { get; set; }

    public string CheckCategory { get; set; } = null!;

    public string CheckName { get; set; } = null!;

    public string Result { get; set; } = null!;

    public string? Details { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual InventoryInspection InventoryInspection { get; set; } = null!;
}

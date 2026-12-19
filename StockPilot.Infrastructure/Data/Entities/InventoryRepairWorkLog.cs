using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryRepairWorkLog
{
    public long InventoryRepairWorkLogId { get; set; }

    public long InventoryRepairId { get; set; }

    public DateTime WorkDate { get; set; }

    public string WorkType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int LabourMinutes { get; set; }

    public long? PerformedByPartyId { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual InventoryRepair InventoryRepair { get; set; } = null!;

    public virtual Party? PerformedByParty { get; set; }
}

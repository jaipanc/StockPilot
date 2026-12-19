using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class InventoryItemAttachment
{
    public long InventoryItemAttachmentId { get; set; }

    public long InventoryItemId { get; set; }

    public long? InventoryInspectionId { get; set; }

    public string AttachmentCategory { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string StorageProvider { get; set; } = null!;

    public string StorageKey { get; set; } = null!;

    public string? ContentType { get; set; }

    public long? FileSizeBytes { get; set; }

    public string? Caption { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    public string? DeletedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual InventoryInspection? InventoryInspection { get; set; }

    public virtual InventoryItem InventoryItem { get; set; } = null!;
}

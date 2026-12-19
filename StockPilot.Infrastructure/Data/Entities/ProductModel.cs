using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class ProductModel
{
    public long ProductModelId { get; set; }

    public long? BrandId { get; set; }

    public long? ProductCategoryId { get; set; }

    public string ModelName { get; set; } = null!;

    public string? ModelNumber { get; set; }

    public string? Specifications { get; set; }

    public string? ProductWebsite { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual ProductCategory? ProductCategory { get; set; }

    public virtual ICollection<PurchaseLine> PurchaseLines { get; set; } = new List<PurchaseLine>();
}

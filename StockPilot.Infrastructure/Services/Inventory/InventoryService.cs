using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions.Inventory;
using StockPilot.Application.Features.Inventory;
using StockPilot.Infrastructure.Data;

namespace StockPilot.Infrastructure.Services.Inventory;

public class InventoryService(
    IDbContextFactory<StockPilotDbContext> dbContextFactory)
    : IInventoryService
{
    public async Task<List<InventoryListItemDto>> GetInventoryListAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db =
            await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.InventoryItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => new InventoryListItemDto
            {
                InventoryItemId = x.InventoryItemId,

                PrimaryIdentifier = x.ItemIdentifiers
                    .Where(i => !i.IsDeleted && i.IsPrimary)
                    .Select(i => i.IdentifierValue)
                    .FirstOrDefault(),

                IdentifierType = x.ItemIdentifiers
                    .Where(i => !i.IsDeleted && i.IsPrimary)
                    .Select(i => i.IdentifierType)
                    .FirstOrDefault(),

                ItemName = x.PurchaseLine != null
                    ? x.PurchaseLine.ProductModel != null
                        ? x.PurchaseLine.ProductModel.ModelName
                        : x.PurchaseLine.Description
                    : null,

                BrandName = x.PurchaseLine != null &&
                            x.PurchaseLine.ProductModel != null &&
                            x.PurchaseLine.ProductModel.Brand != null
                    ? x.PurchaseLine.ProductModel.Brand.BrandName
                    : null,

                ItemCondition = x.ItemCondition,

                InventoryStatus = x.InventoryStatus,

                WorkflowStage = x.WorkflowStage,

                AcquisitionCost = x.AcquisitionCost,

                AcquisitionCostStatus = x.AcquisitionCostStatus,

                ReceivedDate = x.ReceivedDate,

                HasBeenInspected = x.InventoryInspections.Any()
            })
            .OrderByDescending(x => x.InventoryItemId)
            .ToListAsync(cancellationToken);
    }
}
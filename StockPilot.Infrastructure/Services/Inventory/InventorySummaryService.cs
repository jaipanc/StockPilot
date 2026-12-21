using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions.Inventory;
using StockPilot.Application.Features.Inventory;
using StockPilot.Infrastructure.Data;

namespace StockPilot.Infrastructure.Services.Inventory;

public class InventorySummaryService(
    IDbContextFactory<StockPilotDbContext> dbContextFactory)
    : IInventorySummaryService
{
    public async Task<InventorySummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db =
            await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var inventory = db.InventoryItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        return new InventorySummaryDto
        {
            TotalItems = await inventory.CountAsync(cancellationToken),

            AvailableItems = await inventory.CountAsync(
                x => x.InventoryStatus == "Available",
                cancellationToken),

            ReservedItems = await inventory.CountAsync(
                x => x.InventoryStatus == "Reserved",
                cancellationToken),

            UnderRepairItems = await inventory.CountAsync(
                x => x.InventoryStatus == "UnderRepair",
                cancellationToken),

            ReadyForSaleItems = await inventory.CountAsync(
                x => x.WorkflowStage == "ReadyForSale",
                cancellationToken)
        };
    }
}
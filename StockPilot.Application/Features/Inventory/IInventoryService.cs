using StockPilot.Application.Features.Inventory;

namespace StockPilot.Application.Abstractions.Inventory;

public interface IInventoryService
{
    Task<List<InventoryListItemDto>> GetInventoryListAsync(
        CancellationToken cancellationToken = default);
}
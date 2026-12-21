using StockPilot.Application.Features.Inventory;

namespace StockPilot.Application.Abstractions.Inventory;

public interface IInventoryService
{
    Task<List<InventoryListItemDto>> GetInventoryListAsync(
        CancellationToken cancellationToken = default
    );

    Task<InventoryDetailsDto?> GetInventoryDetailsAsync(
        long inventoryItemId,
        CancellationToken cancellationToken = default
    );

    Task<long> CreateInspectionAsync(
        CreateInventoryInspectionRequest request,
        CancellationToken cancellationToken = default
    );
}

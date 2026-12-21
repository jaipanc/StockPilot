using StockPilot.Application.Features.Inventory;

namespace StockPilot.Application.Abstractions.Inventory;

public interface IInventorySummaryService
{
    Task<InventorySummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default);
}
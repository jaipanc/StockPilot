using StockPilot.Application.Features.Purchasing;

namespace StockPilot.Application.Abstractions.Purchasing;

public interface IPurchasingService
{
    Task<IReadOnlyList<PurchaseProductModelDto>> GetActiveProductModelsAsync(
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<PurchaseTaxCodeDto>> GetActiveTaxCodesAsync(
        CancellationToken cancellationToken = default
    );

    Task<long> CreatePurchaseBatchAsync(
        CreatePurchaseBatchRequest request,
        CancellationToken cancellationToken = default
    );
}

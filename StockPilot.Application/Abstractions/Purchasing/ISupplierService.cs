using StockPilot.Application.Features.Purchasing;

namespace StockPilot.Application.Abstractions.Purchasing;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierListDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<long> CreateAsync(
        CreateSupplierRequest request,
        CancellationToken cancellationToken = default
    );
    Task UpdateAsync(
        long partyId,
        UpdateSupplierRequest request,
        CancellationToken cancellationToken = default
    );
    Task SetActiveStatusAsync(
        long partyId,
        bool isActive,
        CancellationToken cancellationToken = default
    );

    Task<SupplierDetailsDto?> GetByIdAsync(
        long partyId,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<SupplierPurchaseHistoryDto>> GetPurchaseHistoryAsync(
        long partyId,
        CancellationToken cancellationToken = default
    );

    Task<PurchaseBatchDetailsDto?> GetPurchaseBatchDetailsAsync(
        long purchaseBatchId,
        CancellationToken cancellationToken = default
    );
}

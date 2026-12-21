using StockPilot.Application.Features.Purchasing;

namespace StockPilot.Application.Abstractions.Purchasing;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierListDto>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
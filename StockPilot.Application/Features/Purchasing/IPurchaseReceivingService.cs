using StockPilot.Application.Features.Purchasing;

namespace StockPilot.Application.Abstractions.Purchasing;

public interface IPurchaseReceivingService
{
    Task<PurchaseReceiptResultDto> ReceivePurchaseAsync(
        CreatePurchaseReceiptRequest request,
        CancellationToken cancellationToken = default);
}
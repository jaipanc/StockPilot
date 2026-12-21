using System.Data;
using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions.Purchasing;
using StockPilot.Application.Features.Purchasing;
using StockPilot.Infrastructure.Data;
using StockPilot.Infrastructure.Data.Entities;

namespace StockPilot.Infrastructure.Services.Purchasing;

public class PurchaseReceivingService : IPurchaseReceivingService
{
    private readonly IDbContextFactory<StockPilotDbContext> _contextFactory;

    public PurchaseReceivingService(
        IDbContextFactory<StockPilotDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<PurchaseReceiptResultDto> ReceivePurchaseAsync(
        CreatePurchaseReceiptRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.PurchaseBatchId <= 0)
            throw new InvalidOperationException(
                "A valid purchase batch is required.");

        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "At least one receipt line is required.");

        if (request.Lines.Any(l =>
            l.PurchaseLineId <= 0 ||
            l.QuantityReceived <= 0))
        {
            throw new InvalidOperationException(
                "Receipt line quantities and purchase line IDs must be valid.");
        }

        if (request.Lines
            .GroupBy(l => l.PurchaseLineId)
            .Any(g => g.Count() > 1))
        {
            throw new InvalidOperationException(
                "A purchase line can only appear once in a receipt.");
        }

        await using var db =
            await _contextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        // Acquire an update lock on the batch before checking quantities.
        var batch = await db.PurchaseBatches
            .FromSqlInterpolated($"""
                SELECT *
                FROM dbo.PurchaseBatch WITH (UPDLOCK, HOLDLOCK)
                WHERE PurchaseBatchId = {request.PurchaseBatchId}
                  AND IsDeleted = 0
                """)
            .Include(b => b.PurchaseLines
                .Where(l => !l.IsDeleted))
            .FirstOrDefaultAsync(cancellationToken);

        if (batch is null)
            throw new InvalidOperationException(
                "The purchase batch does not exist or is archived.");

        if (batch.BatchStatus != "Draft" &&
            batch.BatchStatus != "PartiallyReceived")
        {
            throw new InvalidOperationException(
                "This purchase batch cannot receive additional goods.");
        }

        if (batch.PurchaseLines.Count == 0)
            throw new InvalidOperationException(
                "The purchase batch has no active purchase lines.");

        var purchaseLines = batch.PurchaseLines
            .ToDictionary(l => l.PurchaseLineId);

        // Validate every requested line belongs to this batch.
        foreach (var lineRequest in request.Lines)
        {
            if (!purchaseLines.TryGetValue(
                lineRequest.PurchaseLineId,
                out var purchaseLine))
            {
                throw new InvalidOperationException(
                    "One or more receipt lines do not belong to this purchase batch or are archived.");
            }

            if (purchaseLine.ReceivedQuantity +
                lineRequest.QuantityReceived > purchaseLine.Quantity)
            {
                throw new InvalidOperationException(
                    $"Cannot receive {lineRequest.QuantityReceived} additional unit(s) for '{purchaseLine.Description}'. " +
                    $"Only {purchaseLine.Quantity - purchaseLine.ReceivedQuantity} unit(s) remain.");
            }
        }

        var receipt = new PurchaseReceipt
        {
            PurchaseBatchId = batch.PurchaseBatchId,
            ReceivedDate = request.ReceivedDate,
            SupplierReference = request.SupplierReference?.Trim(),
            Remarks = request.Remarks?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        db.PurchaseReceipts.Add(receipt);

        await db.SaveChangesAsync(cancellationToken);

        receipt.ReceiptNumber =
            $"PR-{receipt.PurchaseReceiptId:D6}";

        var result = new PurchaseReceiptResultDto
        {
            PurchaseReceiptId = receipt.PurchaseReceiptId,
            ReceiptNumber = receipt.ReceiptNumber,
            PurchaseBatchId = batch.PurchaseBatchId,
            BatchNumber = batch.BatchNumber ?? string.Empty,
            ReceivedDate = receipt.ReceivedDate
        };

        foreach (var lineRequest in request.Lines)
        {
            var purchaseLine =
                purchaseLines[lineRequest.PurchaseLineId];

            var receiptLine = new PurchaseReceiptLine
            {
                PurchaseReceiptId = receipt.PurchaseReceiptId,
                PurchaseLineId = purchaseLine.PurchaseLineId,
                QuantityReceived = lineRequest.QuantityReceived,
                Remarks = lineRequest.Remarks?.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            db.PurchaseReceiptLines.Add(receiptLine);

            await db.SaveChangesAsync(cancellationToken);

            var inventoryItemIds = new List<long>();

            for (var i = 0; i < lineRequest.QuantityReceived; i++)
            {
                var inventoryItem = new InventoryItem
                {
                    PurchaseLineId = purchaseLine.PurchaseLineId,
                    PurchaseReceiptLineId =
                        receiptLine.PurchaseReceiptLineId,

                    ItemCondition = "Uninspected",
                    InventoryStatus = "Available",
                    WorkflowStage = "Received",

                    AcquisitionCost = null,
                    AcquisitionCostStatus = "Pending",

                    ReceivedDate = request.ReceivedDate,

                    InternalAssetTag = null,
                    Notes = null,

                    CreatedAtUtc = DateTime.UtcNow
                };

                db.InventoryItems.Add(inventoryItem);

                await db.SaveChangesAsync(cancellationToken);

                db.InventoryStatusHistories.Add(
                    new InventoryStatusHistory
                    {
                        InventoryItemId =
                            inventoryItem.InventoryItemId,
                        PreviousStatus = null,
                        NewStatus = "Available",
                        Reason = "Purchase receipt"
                    });

                db.InventoryWorkflowHistories.Add(
                    new InventoryWorkflowHistory
                    {
                        InventoryItemId =
                            inventoryItem.InventoryItemId,
                        PreviousStage = null,
                        NewStage = "Received",
                        Reason = "Purchase receipt"
                    });

                inventoryItemIds.Add(
                    inventoryItem.InventoryItemId);
            }

            purchaseLine.ReceivedQuantity +=
                lineRequest.QuantityReceived;

            result.Lines.Add(new PurchaseReceiptResultLineDto
            {
                PurchaseLineId = purchaseLine.PurchaseLineId,
                Description = purchaseLine.Description,
                QuantityReceived = lineRequest.QuantityReceived,
                TotalReceivedQuantity =
                    purchaseLine.ReceivedQuantity,
                RemainingQuantity =
                    purchaseLine.Quantity -
                    purchaseLine.ReceivedQuantity,
                InventoryItemIds = inventoryItemIds
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        batch.BatchStatus = batch.PurchaseLines.All(
            l => l.ReceivedQuantity == l.Quantity)
                ? "Received"
                : "PartiallyReceived";

        result.BatchStatus = batch.BatchStatus;

        await db.SaveChangesAsync(cancellationToken);

        result.TotalUnitsReceived =
            request.Lines.Sum(l => l.QuantityReceived);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }
}
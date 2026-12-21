
using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions.Purchasing;
using StockPilot.Application.Features.Purchasing;
using StockPilot.Infrastructure.Data;
using StockPilot.Infrastructure.Data.Entities;

namespace StockPilot.Infrastructure.Services.Purchasing;

public class PurchasingService : IPurchasingService
{
    private readonly IDbContextFactory<StockPilotDbContext> _dbContextFactory;

    public PurchasingService(
        IDbContextFactory<StockPilotDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<IReadOnlyList<PurchaseProductModelDto>>
        GetActiveProductModelsAsync(
            CancellationToken cancellationToken = default)
    {
        await using var db =
            await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.ProductModels
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.ModelName)
            .Select(p => new PurchaseProductModelDto
            {
                ProductModelId = p.ProductModelId,
                ModelName = p.ModelName,
                ModelNumber = p.ModelNumber,
                BrandName = p.Brand != null
                    ? p.Brand.BrandName
                    : null,
                CategoryName = p.ProductCategory != null
                    ? p.ProductCategory.CategoryName
                    : null
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseTaxCodeDto>>
        GetActiveTaxCodesAsync(
            CancellationToken cancellationToken = default)
    {
        await using var db =
            await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var today = DateOnly.FromDateTime(DateTime.Today);

        return await db.TaxCodes
            .AsNoTracking()
            .Where(t =>
                t.IsActive &&
                (!t.EffectiveFrom.HasValue || t.EffectiveFrom <= today) &&
                (!t.EffectiveTo.HasValue || t.EffectiveTo >= today))
            .OrderBy(t => t.TaxCode1)
            .Select(t => new PurchaseTaxCodeDto
            {
                TaxCodeId = t.TaxCodeId,
                TaxCode = t.TaxCode1,
                TaxName = t.TaxName,
                TaxRate = t.TaxRate
            })
            .ToListAsync(cancellationToken);
    }


    public async Task<long> CreatePurchaseBatchAsync(
        CreatePurchaseBatchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.SupplierPartyId <= 0)
            throw new InvalidOperationException("A valid supplier is required.");

        if (request.Lines is null || request.Lines.Count == 0)
            throw new InvalidOperationException(
                "At least one purchase line is required.");

        if (request.Lines.Any(l =>
            l.Quantity <= 0 ||
            l.UnitCost < 0 ||
            l.DiscountAmount < 0))
        {
            throw new InvalidOperationException(
                "Purchase line quantities and amounts are invalid.");
        }

        if (request.Lines.Any(l =>
            l.DiscountAmount > l.Quantity * l.UnitCost))
        {
            throw new InvalidOperationException(
                "A line discount cannot exceed its gross amount.");
        }

        await using var db =
            await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        var supplier = await db.Parties
            .Include(p => p.RoleCodes)
            .FirstOrDefaultAsync(
                p => p.PartyId == request.SupplierPartyId,
                cancellationToken);

        if (supplier is null ||
            !supplier.IsActive ||
            !supplier.RoleCodes.Any(r => r.RoleCode == "SUPPLIER"))
        {
            throw new InvalidOperationException(
                "The selected supplier does not exist, is inactive, or is not registered as a supplier.");
        }

        var productModelIds = request.Lines
            .Where(l => l.ProductModelId.HasValue)
            .Select(l => l.ProductModelId!.Value)
            .Distinct()
            .ToList();

        var taxCodeIds = request.Lines
            .Where(l => l.TaxCodeId.HasValue)
            .Select(l => l.TaxCodeId!.Value)
            .Distinct()
            .ToList();

        var productModels = await db.ProductModels
            .Where(p =>
                productModelIds.Contains(p.ProductModelId) &&
                p.IsActive)
            .Select(p => p.ProductModelId)
            .ToListAsync(cancellationToken);

        if (productModels.Count != productModelIds.Count)
            throw new InvalidOperationException(
                "One or more selected product models are invalid or inactive.");

        var taxCodes = await db.TaxCodes
            .Where(t =>
                taxCodeIds.Contains(t.TaxCodeId) &&
                t.IsActive &&
                (!t.EffectiveFrom.HasValue ||
                 t.EffectiveFrom <= request.PurchaseDate) &&
                (!t.EffectiveTo.HasValue ||
                 t.EffectiveTo >= request.PurchaseDate))
            .ToDictionaryAsync(t => t.TaxCodeId, cancellationToken);

        if (taxCodes.Count != taxCodeIds.Count)
            throw new InvalidOperationException(
                "One or more selected tax codes are invalid or not effective on the purchase date.");

        var batch = new PurchaseBatch
        {
            SupplierPartyId = request.SupplierPartyId,
            PurchaseDate = request.PurchaseDate,
            BatchStatus = "Draft",
            Source = request.Source?.Trim(),
            ReferenceNumber = request.ReferenceNumber?.Trim(),
            Remarks = request.Remarks?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        for (var i = 0; i < request.Lines.Count; i++)
        {
            var lineRequest = request.Lines[i];

            var grossAmount =
                lineRequest.Quantity * lineRequest.UnitCost;

            var taxableAmount =
                grossAmount - lineRequest.DiscountAmount;

            decimal taxAmount = 0m;

            if (lineRequest.TaxCodeId.HasValue)
            {
                var taxRate = taxCodes[lineRequest.TaxCodeId.Value].TaxRate;

                if (taxRate < 0)
                    throw new InvalidOperationException(
                        "The selected tax code has an invalid tax rate.");

                taxAmount = Math.Round(
                    taxableAmount * taxRate / 100m,
                    4,
                    MidpointRounding.AwayFromZero);
            }

            batch.PurchaseLines.Add(new PurchaseLine
            {
                LineNumber = i + 1,
                ProductModelId = lineRequest.ProductModelId,
                Description = lineRequest.Description.Trim(),
                Quantity = lineRequest.Quantity,
                ReceivedQuantity = 0,
                UnitCost = lineRequest.UnitCost,
                DiscountAmount = lineRequest.DiscountAmount,
                TaxCodeId = lineRequest.TaxCodeId,
                TaxAmount = taxAmount,
                Remarks = lineRequest.Remarks?.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        db.PurchaseBatches.Add(batch);

        await db.SaveChangesAsync(cancellationToken);

        batch.BatchNumber = $"PB-{batch.PurchaseBatchId:D6}";

        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return batch.PurchaseBatchId;
    }

}

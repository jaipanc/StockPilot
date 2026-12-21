using System.Data;
using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions.Inventory;
using StockPilot.Application.Features.Inventory;
using StockPilot.Infrastructure.Data;
using StockPilot.Infrastructure.Data.Entities;

namespace StockPilot.Infrastructure.Services.Inventory;

public class InventoryService(IDbContextFactory<StockPilotDbContext> dbContextFactory)
    : IInventoryService
{
    public async Task<List<InventoryListItemDto>> GetInventoryListAsync(
        CancellationToken cancellationToken = default
    )
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db
            .InventoryItems.AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => new InventoryListItemDto
            {
                InventoryItemId = x.InventoryItemId,

                PrimaryIdentifier = x
                    .ItemIdentifiers.Where(i => !i.IsDeleted && i.IsPrimary)
                    .Select(i => i.IdentifierValue)
                    .FirstOrDefault(),

                IdentifierType = x
                    .ItemIdentifiers.Where(i => !i.IsDeleted && i.IsPrimary)
                    .Select(i => i.IdentifierType)
                    .FirstOrDefault(),

                ItemName =
                    x.PurchaseLine != null
                        ? x.PurchaseLine.ProductModel != null
                            ? x.PurchaseLine.ProductModel.ModelName
                            : x.PurchaseLine.Description
                        : null,

                BrandName =
                    x.PurchaseLine != null
                    && x.PurchaseLine.ProductModel != null
                    && x.PurchaseLine.ProductModel.Brand != null
                        ? x.PurchaseLine.ProductModel.Brand.BrandName
                        : null,

                ItemCondition = x.ItemCondition,

                InventoryStatus = x.InventoryStatus,

                WorkflowStage = x.WorkflowStage,

                AcquisitionCost = x.AcquisitionCost,

                AcquisitionCostStatus = x.AcquisitionCostStatus,

                ReceivedDate = x.ReceivedDate,

                HasBeenInspected = x.InventoryInspections.Any(),
            })
            .OrderByDescending(x => x.InventoryItemId)
            .ToListAsync(cancellationToken);
    }

    public async Task<InventoryDetailsDto?> GetInventoryDetailsAsync(
        long inventoryItemId,
        CancellationToken cancellationToken = default
    )
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db
            .InventoryItems.AsNoTracking()
            .Where(x => x.InventoryItemId == inventoryItemId && !x.IsDeleted)
            .Select(x => new InventoryDetailsDto
            {
                InventoryItemId = x.InventoryItemId,

                ItemName =
                    x.PurchaseLine != null && x.PurchaseLine.ProductModel != null
                        ? x.PurchaseLine.ProductModel.ModelName
                    : x.PurchaseLine != null ? x.PurchaseLine.Description
                    : null,

                BrandName =
                    x.PurchaseLine != null
                    && x.PurchaseLine.ProductModel != null
                    && x.PurchaseLine.ProductModel.Brand != null
                        ? x.PurchaseLine.ProductModel.Brand.BrandName
                        : null,

                ModelNumber =
                    x.PurchaseLine != null && x.PurchaseLine.ProductModel != null
                        ? x.PurchaseLine.ProductModel.ModelNumber
                        : null,

                PurchaseDescription = x.PurchaseLine != null ? x.PurchaseLine.Description : null,

                ItemCondition = x.ItemCondition,
                InventoryStatus = x.InventoryStatus,
                WorkflowStage = x.WorkflowStage,
                AcquisitionCost = x.AcquisitionCost,
                AcquisitionCostStatus = x.AcquisitionCostStatus,
                ReceivedDate = x.ReceivedDate,
                Notes = x.Notes,

                Identifiers = x
                    .ItemIdentifiers.Where(i => !i.IsDeleted)
                    .OrderByDescending(i => i.IsPrimary)
                    .ThenBy(i => i.IdentifierType)
                    .Select(i => new InventoryIdentifierDto
                    {
                        ItemIdentifierId = i.ItemIdentifierId,
                        IdentifierType = i.IdentifierType,
                        IdentifierValue = i.IdentifierValue,
                        IsPrimary = i.IsPrimary,
                    })
                    .ToList(),

                Inspections = x
                    .InventoryInspections.OrderByDescending(i => i.InspectionDate)
                    .Select(i => new InventoryInspectionHistoryDto
                    {
                        InventoryInspectionId = i.InventoryInspectionId,
                        InspectionDate = i.InspectionDate,
                        InspectionType = i.InspectionType,
                        InspectionResult = i.InspectionResult,
                        PhysicalCondition = i.PhysicalCondition,
                        FunctionalCondition = i.FunctionalCondition,
                    })
                    .ToList(),
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<long> CreateInspectionAsync(
        CreateInventoryInspectionRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var inspectionTypes = new[] { "Initial", "PostRepair", "PreSale", "FollowUp" };

        var inspectionResults = new[] { "Pass", "PassWithIssues", "Fail", "Inconclusive" };

        var physicalConditions = new[] { "Damaged", "Poor", "Fair", "Good", "Excellent" };

        var functionalConditions = new[]
        {
            "Untested",
            "NonFunctional",
            "PartiallyFunctional",
            "FullyFunctional",
        };

        var itemConditions = new[]
        {
            "New",
            "Used",
            "Refurbished",
            "Damaged",
            "ForParts",
            "Uninspected",
        };

        var workflowStages = new[]
        {
            "Received",
            "AwaitingInspection",
            "Testing",
            "NeedsRepair",
            "Preparation",
            "ReadyForSale",
            "Listed",
        };

        var checklistResults = new[]
        {
            "Pass",
            "PassWithIssues",
            "Fail",
            "NotTested",
            "NotApplicable",
        };

        if (!inspectionTypes.Contains(request.InspectionType))
            throw new InvalidOperationException("Invalid inspection type.");

        if (!inspectionResults.Contains(request.InspectionResult))
            throw new InvalidOperationException("Invalid inspection result.");

        if (!workflowStages.Contains(request.NextWorkflowStage))
            throw new InvalidOperationException("Invalid workflow stage.");

        if (!itemConditions.Contains(request.ItemCondition))
            throw new InvalidOperationException("Invalid inventory item condition.");

        if (
            request.PhysicalCondition != null
            && !physicalConditions.Contains(request.PhysicalCondition)
        )
            throw new InvalidOperationException("Invalid physical condition.");

        if (
            request.FunctionalCondition != null
            && !functionalConditions.Contains(request.FunctionalCondition)
        )
            throw new InvalidOperationException("Invalid functional condition.");

        if (request.BatteryHealthPercent is < 0 or > 100)
            throw new InvalidOperationException("Battery health must be between 0 and 100.");

        foreach (var result in request.ChecklistResults)
        {
            if (!checklistResults.Contains(result.Result))
                throw new InvalidOperationException("Invalid checklist result.");

            if (
                string.IsNullOrWhiteSpace(result.CheckCategory)
                || string.IsNullOrWhiteSpace(result.CheckName)
            )
                throw new InvalidOperationException("Checklist category and name are required.");
        }

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken
        );

        var item = await db.InventoryItems.FirstOrDefaultAsync(
            x => x.InventoryItemId == request.InventoryItemId && !x.IsDeleted,
            cancellationToken
        );

        if (item == null)
            throw new InvalidOperationException("Inventory item not found.");

        var previousStage = item.WorkflowStage;
        item.ItemCondition = request.ItemCondition;

        var inspection = new InventoryInspection
        {
            InventoryItemId = item.InventoryItemId,
            InspectionDate = request.InspectionDate,
            InspectionType = request.InspectionType,
            InspectionResult = request.InspectionResult,
            PhysicalCondition = request.PhysicalCondition,
            FunctionalCondition = request.FunctionalCondition,
            BatteryHealthPercent = request.BatteryHealthPercent,
            Defects = request.Defects,
            Observations = request.Observations,
            RecommendedAction = request.RecommendedAction,
            Remarks = request.Remarks,
            CreatedAtUtc = DateTime.UtcNow,
        };

        db.InventoryInspections.Add(inspection);

        foreach (var result in request.ChecklistResults)
        {
            db.InspectionChecklistResults.Add(
                new InspectionChecklistResult
                {
                    InventoryInspection = inspection,
                    CheckCategory = result.CheckCategory.Trim(),
                    CheckName = result.CheckName.Trim(),
                    Result = result.Result,
                    Details = result.Details,
                    CreatedAtUtc = DateTime.UtcNow,
                }
            );
        }

        if (previousStage != request.NextWorkflowStage)
        {
            item.WorkflowStage = request.NextWorkflowStage;

            db.InventoryWorkflowHistories.Add(
                new InventoryWorkflowHistory
                {
                    InventoryItemId = item.InventoryItemId,
                    PreviousStage = previousStage,
                    NewStage = request.NextWorkflowStage,
                    ChangedAtUtc = DateTime.UtcNow,
                    Reason = "Inventory inspection",
                    Remarks = request.Remarks,
                }
            );
        }

        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return inspection.InventoryInspectionId;
    }
}

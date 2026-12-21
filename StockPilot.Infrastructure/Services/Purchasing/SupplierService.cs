using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions.Purchasing;
using StockPilot.Application.Features.Purchasing;
using StockPilot.Infrastructure.Data;
using StockPilot.Infrastructure.Data.Entities;

namespace StockPilot.Infrastructure.Services.Purchasing;

public class SupplierService(IDbContextFactory<StockPilotDbContext> dbContextFactory)
    : ISupplierService
{
    public async Task<IReadOnlyList<SupplierListDto>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db
            .Parties.AsNoTracking()
            .Where(p => p.RoleCodes.Any(r => r.RoleCode == "SUPPLIER"))
            .OrderBy(p => p.DisplayName)
            .Select(p => new SupplierListDto
            {
                PartyId = p.PartyId,
                DisplayName = p.DisplayName,
                PartyType = p.PartyType,
                ContactName = p.ContactName,
                Phone = p.Phone,
                Email = p.Email,
                City = p.City,
                Province = p.Province,
                IsActive = p.IsActive,
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<long> CreateAsync(
        CreateSupplierRequest request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        var displayName = request.DisplayName.Trim();

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Supplier name is required.");

        if (request.PartyType is not ("Individual" or "Business" or "Other"))
            throw new ArgumentException("Invalid supplier type.");

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var supplierRole = await db.PartyRoles.SingleOrDefaultAsync(
            r => r.RoleCode == "SUPPLIER",
            cancellationToken
        );

        if (supplierRole is null)
            throw new InvalidOperationException("The SUPPLIER role was not found in the database.");

        var supplier = new Party
        {
            PartyType = request.PartyType,
            DisplayName = displayName,
            CompanyName = request.CompanyName?.Trim(),
            ContactName = request.ContactName?.Trim(),
            Phone = request.Phone?.Trim(),
            Email = request.Email?.Trim(),
            AddressLine1 = request.AddressLine1?.Trim(),
            AddressLine2 = request.AddressLine2?.Trim(),
            City = request.City?.Trim(),
            Province = request.Province?.Trim(),
            PostalCode = request.PostalCode?.Trim(),
            CountryCode = request.CountryCode?.Trim()?.ToUpperInvariant(),
            Notes = request.Notes?.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
        };

        supplier.RoleCodes.Add(supplierRole);

        db.Parties.Add(supplier);

        await db.SaveChangesAsync(cancellationToken);

        return supplier.PartyId;
    }
}

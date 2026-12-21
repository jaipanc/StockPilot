using Microsoft.EntityFrameworkCore;
using StockPilot.Application.Abstractions.Purchasing;
using StockPilot.Application.Features.Purchasing;
using StockPilot.Infrastructure.Data;

namespace StockPilot.Infrastructure.Services.Purchasing;

public class SupplierService(
    IDbContextFactory<StockPilotDbContext> dbContextFactory)
    : ISupplierService
{
    public async Task<IReadOnlyList<SupplierListDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db =
            await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Parties
            .AsNoTracking()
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
                IsActive = p.IsActive
            })
            .ToListAsync(cancellationToken);
    }
}
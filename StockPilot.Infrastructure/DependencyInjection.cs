using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StockPilot.Infrastructure.Data;
using StockPilot.Application.Abstractions.Inventory;
using StockPilot.Infrastructure.Services.Inventory;
using StockPilot.Application.Abstractions.Purchasing;
using StockPilot.Infrastructure.Services.Purchasing;

namespace StockPilot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContextFactory<StockPilotDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<IInventorySummaryService, InventorySummaryService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IPurchasingService, PurchasingService>();
        services.AddScoped<IPurchaseReceivingService, PurchaseReceivingService>();
        return services;
    }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StockPilot.Infrastructure.Data;
using StockPilot.Application.Abstractions.Inventory;
using StockPilot.Infrastructure.Services.Inventory;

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
        return services;
    }
}
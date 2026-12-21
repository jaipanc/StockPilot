using Microsoft.EntityFrameworkCore;
using StockPilot.Web.Components;
using StockPilot.Application;
using StockPilot.Infrastructure;

namespace StockPilot.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();

            var connectionString = builder.Configuration.GetConnectionString("StockPilot")
                ?? throw new InvalidOperationException(
                    "StockPilot database connection string is missing."
                );
            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(connectionString);
            //builder.Services.AddDbContextFactory<StockPilotDbContext>(options =>
            //    options.UseSqlServer(connectionString)
            //);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

            await app.RunAsync();
        }
    }
}

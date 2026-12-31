using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SaruFin.Application.Interfaces;
using SaruFin.Infrastructure.Market;
using SaruFin.Infrastructure.Persistence;
using SaruFin.Infrastructure.Repository;

namespace SaruFin.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));
        
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IFixedIncomeProductRepository, FixedIncomeProductRepository>();
        
        services.AddMemoryCache();
        services.AddHttpClient<IQuoteProvider, BrapiQuoteProvider>(c =>
        {
            c.BaseAddress = new Uri("https://brapi.dev/api/");
            c.DefaultRequestHeaders.Authorization = new("Bearer", config["Brapi:Token"]);
        });
        services.AddHttpClient<ICdiProvider, BcbCdiProvider>(c =>
            c.BaseAddress = new Uri("https://api.bcb.gov.br/"));

        var holidays = config.GetSection("B3:Holidays").GetChildren()
            .Select(h => DateOnly.Parse(h.Value!)).ToHashSet();
        services.AddSingleton<IMarketCalendar>(new B3Calendar(holidays));
        
        return services;
    }
}
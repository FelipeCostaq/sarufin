using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SaruFin.Application.Interfaces;
using SaruFin.Infrastructure.Persistence;
using SaruFin.Infrastructure.Repository;

namespace SaruFin.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));
        
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IFixedIncomeProductRepository, FixedIncomeProductRepository>();
        
        return services;
    }
}
using Microsoft.EntityFrameworkCore;
using SaruFin.Domain.Entities;
using SaruFin.Domain.Enums;

namespace SaruFin.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (!await db.Assets.AnyAsync())
            db.Assets.AddRange(
                new Asset("MXRF11", "Maxi Renda", AssetType.Fii),
                new Asset("HGLG11", "CGHG Logística", AssetType.Fii),
                new Asset("PETR4", "Petrobras PN", AssetType.Stock),
                new Asset("VALE3", "Vale ON", AssetType.Stock),
                new Asset("ITUB4", "Itaú Unibanco PN", AssetType.Stock));

        if (!await db.FixedIncomeProducts.AnyAsync())
            db.FixedIncomeProducts.AddRange(
                new FixedIncomeProduct("CDB Liquidez Diária", FixedIncomeKind.Cdb,
                    RateType.CdiPercentage, 100m, 24, true),
                new FixedIncomeProduct("CDB Prefixado 2 anos", FixedIncomeKind.Cdb,
                    RateType.Prefixed, 12m, 24, false),
                new FixedIncomeProduct("LCI 1 ano", FixedIncomeKind.Lci,
                    RateType.CdiPercentage, 92m, 12, false),
                new FixedIncomeProduct("LCA 1 ano", FixedIncomeKind.Lca,
                    RateType.CdiPercentage, 91m, 12, false));

        await db.SaveChangesAsync();
    }
}
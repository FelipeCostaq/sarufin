using Microsoft.EntityFrameworkCore;
using SaruFin.Application.Interfaces;
using SaruFin.Domain.Entities;
using SaruFin.Infrastructure.Persistence;

namespace SaruFin.Infrastructure.Repository;

public class AssetRepository(AppDbContext db) : IAssetRepository
{
    public async Task<Asset?> GetByTickerAsync(string ticker, CancellationToken ct)
    {
        return await db.Assets.SingleOrDefaultAsync(a => a.Ticker == ticker, ct);
    }
}
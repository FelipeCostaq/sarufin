using SaruFin.Domain.Entities;

namespace SaruFin.Application.Interfaces;

public interface IAssetRepository
{
    Task<Asset?> GetByTickerAsync(string ticker, CancellationToken ct);
}
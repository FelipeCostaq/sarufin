using SaruFin.Domain.Entities;

namespace SaruFin.Application.Interfaces;

public interface IWalletRepository
{
    Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken ct);

    void Add(Wallet wallet);

    Task SaveChangesAsync(CancellationToken ct);
}
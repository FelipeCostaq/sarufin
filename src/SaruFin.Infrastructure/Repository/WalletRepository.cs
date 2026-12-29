using Microsoft.EntityFrameworkCore;
using SaruFin.Application.Interfaces;
using SaruFin.Domain.Entities;
using SaruFin.Infrastructure.Persistence;

namespace SaruFin.Infrastructure.Repository;

public class WalletRepository(AppDbContext db) : IWalletRepository
{
    public async Task<Wallet?> GetByUserIdAsync(Guid userId, CancellationToken ct)
    {
        return await db.Wallets.Include(w => w.Entries).Include(w => w.Trades).Include(w => w.Investments).AsSplitQuery() .SingleOrDefaultAsync(w => w.UserId == userId, ct);
    }

    public void Add(Wallet wallet)
    { 
        db.Add(wallet);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
}
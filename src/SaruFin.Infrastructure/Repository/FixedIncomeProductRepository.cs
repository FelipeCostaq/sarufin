using Microsoft.EntityFrameworkCore;
using SaruFin.Application.Interfaces;
using SaruFin.Domain.Entities;
using SaruFin.Infrastructure.Persistence;

namespace SaruFin.Infrastructure.Repository;

public class FixedIncomeProductRepository(AppDbContext db) : IFixedIncomeProductRepository
{
    public async Task<FixedIncomeProduct?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await db.FixedIncomeProducts.SingleOrDefaultAsync(p => p.Id == id, ct);
    }
}
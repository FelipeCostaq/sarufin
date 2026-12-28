using SaruFin.Domain.Entities;

namespace SaruFin.Application.Interfaces;

public interface IFixedIncomeProductRepository
{
    Task<FixedIncomeProduct?> GetByIdAsync(Guid id, CancellationToken ct);
}
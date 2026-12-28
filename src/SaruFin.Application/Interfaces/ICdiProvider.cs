namespace SaruFin.Application.Interfaces;

public interface ICdiProvider
{
    Task<IReadOnlyList<decimal>> GetDailyRatesAsync(DateOnly from, DateOnly to, CancellationToken ct);
}
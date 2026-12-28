using SaruFin.Application.DTOs;

namespace SaruFin.Application.Interfaces;

public interface IQuoteProvider
{
    Task<Quote?> GetQuoteAsync(string ticker, CancellationToken ct);
}
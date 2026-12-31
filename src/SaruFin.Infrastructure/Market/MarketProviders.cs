using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using SaruFin.Application.DTOs;
using SaruFin.Application.Interfaces;

namespace SaruFin.Infrastructure.Market;

public class BrapiQuoteProvider(HttpClient http, IMemoryCache cache) : IQuoteProvider
{
    public async Task<Quote?> GetQuoteAsync(string ticker, CancellationToken ct)
    {
        if (cache.TryGetValue($"quote:{ticker}", out Quote? cached)) return cached;

        using var response = await http.GetAsync($"quote/{Uri.EscapeDataString(ticker)}", ct);
        
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        
        var result = json.GetProperty("results")[0];

        if (result.TryGetProperty("data", out var data)) result = data;

        var quote = new Quote(ticker, result.GetProperty("regularMarketPrice").GetDecimal());
        
        return cache.Set($"quote:{ticker}", quote, TimeSpan.FromMinutes(5));
    }
}

public class BcbCdiProvider(HttpClient http) : ICdiProvider
{
    private record Item(string Valor);

    public async Task<IReadOnlyList<decimal>> GetDailyRatesAsync(DateOnly from, DateOnly to, CancellationToken ct)
    {
        if (from >= to) return [];

        var br = CultureInfo.GetCultureInfo("pt-BR");
        var url = "dados/serie/bcdata.sgs.12/dados?formato=json" +    $"&dataInicial={from.ToString("dd/MM/yyyy", br)}" + $"&dataFinal={to.AddDays(-1).ToString("dd/MM/yyyy", br)}";

        using var response = await http.GetAsync(url, ct);
        
        if (response.StatusCode == HttpStatusCode.NotFound) return []; // sem dia útil no período
        
        response.EnsureSuccessStatusCode();

        var items = await response.Content.ReadFromJsonAsync<List<Item>>(ct) ?? [];
        
        return items.Select(i => decimal.Parse(i.Valor, CultureInfo.InvariantCulture)).ToList();
    }
}

public class B3Calendar(IReadOnlySet<DateOnly> holidays) : IMarketCalendar
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public bool IsOpen(DateTime utcNow)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(utcNow, Zone);
        var time = TimeOnly.FromDateTime(local);

        return local.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !holidays.Contains(DateOnly.FromDateTime(local)) && time >= new TimeOnly(10, 0) && time < new TimeOnly(17, 55);
    }
}
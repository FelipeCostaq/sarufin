using SaruFin.Domain.Enums;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Domain.Services;

public static class TaxCalculator
{
    public static Money NetValue(FixedIncomeKind kind, Money principal, Money gross,
        DateOnly start, DateOnly end)
    {
        var gain = Math.Max(0, gross.Amount - principal.Amount);
        var days = end.DayNumber - start.DayNumber;

        // IOF: só no CDB, em resgates com menos de 30 dias
        var iof = kind == FixedIncomeKind.Cdb && days < 30 ? gain * ((30 - days) * 100 / 30) / 100 : 0;

        var rate = kind == FixedIncomeKind.Cdb ? days switch { <= 180 => 0.225m, <= 360 => 0.20m, <= 720 => 0.175m, _ => 0.15m } : start.Year <= 2026 ? 0m : 0.05m;

        return new Money(gross.Amount - iof - (gain - iof) * rate);
    }
}
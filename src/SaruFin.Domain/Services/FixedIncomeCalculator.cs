using SaruFin.Domain.Enums;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Domain.Services;

public class FixedIncomeCalculator
{
    public static Money GrossValue(Money principal, RateType type, decimal rate,
        IReadOnlyList<decimal> dailyCdi)
    {
        decimal factor;

        if (type == RateType.Prefixed)
        {
            factor = (decimal)Math.Pow((double)(1m + rate / 100m), dailyCdi.Count / 252.0);
        }
        else
        {
            factor = 1m;
            var cdiMultiplier = rate / 100m;

            foreach (var cdi in dailyCdi)
            {
                // Fator diário arredondado em 8 casas (padrão B3)
                var dailyFactor = Math.Round(1m + (cdi / 100m) * cdiMultiplier, 8, MidpointRounding.AwayFromZero);
            
                // Fator acumulado truncado em 16 casas
                factor = Truncate(factor * dailyFactor, 16);
            }
        }

        // Valor bruto final truncado em 2 casas decimais
        var grossAmount = Truncate(principal.Amount * factor, 2);
        return new Money(grossAmount);
    }

    private static decimal Truncate(decimal value, int decimals)
    {
        var step = (decimal)Math.Pow(10, decimals);
        return Math.Truncate(value * step) / step;
    }
}
using SaruFin.Domain.Enums;
using SaruFin.Domain.Exceptions;

namespace SaruFin.Domain.Entities;

public class FixedIncomeProduct : Entity
{
    public string Name { get; private set; } = string.Empty;
    public FixedIncomeKind Kind { get; private set; }
    public RateType RateType { get; private set; }
    public decimal Rate { get; private set; }
    public int TermMonths { get; private set; }
    public bool DailyLiquidity { get; private set; }
    
    private FixedIncomeProduct() {}

    public FixedIncomeProduct(string name, FixedIncomeKind kind, RateType rateType, decimal rate, int termMonths,
        bool dailyLiquidity)
    {
        if (rate <= 0 || termMonths <= 0) throw new DomainException("Taxa e prazo devem ser positivos.");

        Name = name;
        Kind = kind;
        RateType = rateType;
        Rate = rate;
        TermMonths = termMonths;
        DailyLiquidity = dailyLiquidity;
    }
}
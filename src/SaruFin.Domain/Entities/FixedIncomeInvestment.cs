using SaruFin.Domain.Enums;
using SaruFin.Domain.Exceptions;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Domain.Entities;

public class FixedIncomeInvestment : Entity
{
    public Guid ProductId { get; private set; }
    public Money Amount { get; private set; }
    public RateType RateType { get; private set; }
    public decimal Rate { get; private set; }
    public bool DailyLiquidity { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly MaturityDate { get; private set; }
    public DateOnly? RedeemedAt { get; private set; }
    public FixedIncomeKind Kind { get; private set; }

    private FixedIncomeInvestment() { }

    internal FixedIncomeInvestment(FixedIncomeProduct product, Money amount, DateOnly today)
    {
        ProductId = product.Id;
        Kind = product.Kind;
        Amount = amount;
        RateType = product.RateType;
        Rate = product.Rate;
        DailyLiquidity = product.DailyLiquidity;
        StartDate = today;
        MaturityDate = today.AddMonths(product.TermMonths);
    }

    internal void Redeem(DateOnly today)
    {
        if (RedeemedAt is not null) throw new DomainException("Aplicação já resgatada.");
        
        if (!DailyLiquidity && today < MaturityDate) throw new DomainException("Ainda não venceu.");
        
        RedeemedAt = today;
    }
}
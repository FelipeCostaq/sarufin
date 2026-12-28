using SaruFin.Domain.Exceptions;

namespace SaruFin.Domain.ValueObjects;

public readonly record struct Money
{
    public Decimal Amount { get; }

    public Money(decimal amount)
    {
        if (amount < 0) throw new DomainException("Valor não pode ser negativo.");

        Amount = Math.Round(amount, 2);
    }

    public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);
    public static Money operator -(Money a, Money b) => new(a.Amount - b.Amount);
    public static Money operator *(Money a, int quantity) => new(a.Amount * quantity);
}
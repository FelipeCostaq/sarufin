using SaruFin.Domain.Enums;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Domain.Entities;

public class WalletEntry : Entity
{
    public EntryType Type { get; private set; }
    public Money Amount { get; private set; }
    public DateTime OccurredAt { get; private set; }

    private WalletEntry() { }

    internal WalletEntry(EntryType type, Money amount, DateTime occurredAt) =>
        (Type, Amount, OccurredAt) = (type, amount, occurredAt);
}
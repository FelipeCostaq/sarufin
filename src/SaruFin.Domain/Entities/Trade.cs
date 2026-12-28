using SaruFin.Domain.Enums;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Domain.Entities;

public class Trade : Entity
{
    public Guid AssetId { get; private set; }
    public TradeSide Side { get; private set; }
    public TradeSource Source { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }
    public DateTime ExecutedAt { get; private set; } // UTC

    private Trade() { }

    internal Trade(Guid assetId, TradeSide side, TradeSource source, int quantity, Money unitPrice, DateTime executedAt) => (AssetId, Side, Source, Quantity, UnitPrice, ExecutedAt) = (assetId, side, source, quantity, unitPrice, executedAt);
}
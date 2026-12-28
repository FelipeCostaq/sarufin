using SaruFin.Domain.Enums;
using SaruFin.Domain.Exceptions;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Domain.Entities;

public class Wallet : Entity
{
    private readonly List<WalletEntry> _entries = [];
    private readonly List<Trade> _trades = [];
    private readonly List<FixedIncomeInvestment> _investments = [];

    public Guid UserId { get; private set; }
    public Money Balance { get; private set; }
    public IReadOnlyCollection<WalletEntry> Entries => _entries;
    public IReadOnlyCollection<Trade> Trades => _trades;
    public IReadOnlyCollection<FixedIncomeInvestment> Investments => _investments;

    private Wallet() { }
    public Wallet(Guid userId) => UserId = userId;

    public void Deposit(Money amount, DateTime now) => Credit(EntryType.Deposit, amount, now);

    public void ExecuteTrade(Asset asset, TradeSide side, TradeSource source, int quantity, Money price, DateTime executedAt, DateTime now, bool marketOpen)
    {
        if (quantity <= 0 || price.Amount <= 0) throw new DomainException("Quantidade e preço devem ser positivos.");
        if (source == TradeSource.Market && !marketOpen) throw new DomainException("Bolsa fechada.");
        if (executedAt > now) throw new DomainException("Data não pode ser futura.");

        var trade = new Trade(asset.Id, side, source, quantity, price, executedAt);
        
        EnsureNeverNegative(trade);

        if (side == TradeSide.Buy)
        {
            Debit(EntryType.Buy, price * quantity, executedAt);
        }
        else
        {
            Credit(EntryType.Sell, price * quantity, executedAt);
        }

        _trades.Add(trade);
    }

    public void Invest(FixedIncomeProduct product, Money amount, DateTime now)
    {
        Debit(EntryType.Investment, amount, now);
        _investments.Add(new FixedIncomeInvestment(product, amount, DateOnly.FromDateTime(now)));
    }
    
    public void Redeem(Guid investmentId, Money grossValue, DateTime now)
    {
        var investment = _investments.SingleOrDefault(i => i.Id == investmentId) ?? throw new DomainException("Aplicação não encontrada.");
        investment.Redeem(DateOnly.FromDateTime(now));
        Credit(EntryType.Redemption, grossValue, now);
    }

    public Position GetPosition(Guid assetId)
    {
        var quantity = 0;
        var average = 0m;

        foreach (var t in _trades.Where(t => t.AssetId == assetId).OrderBy(t => t.ExecutedAt))
        {
            if (t.Side == TradeSide.Buy)
            {
                average = (average * quantity + t.UnitPrice.Amount * t.Quantity) / (quantity + t.Quantity);
                quantity += t.Quantity;
            }
            else
            {
                quantity -= t.Quantity;
                if (quantity == 0) average = 0;
            }
        }
        return new Position(quantity, average);
    }
    
    private void EnsureNeverNegative(Trade newTrade)
    {
        var quantity = 0;
        foreach (var t in _trades.Append(newTrade) .Where(t => t.AssetId == newTrade.AssetId).OrderBy(t => t.ExecutedAt))
        {
            quantity += t.Side == TradeSide.Buy ? t.Quantity : -t.Quantity;
            if (quantity < 0) throw new DomainException("Você não tem essa quantidade para vender.");
        }
    }

    private void Debit(EntryType type, Money amount, DateTime at)
    {
        if (amount.Amount <= 0) throw new DomainException("Valor deve ser positivo.");
        if (amount.Amount > Balance.Amount) throw new DomainException("Saldo insuficiente.");
        Balance -= amount;
        _entries.Add(new WalletEntry(type, amount, at));
    }

    private void Credit(EntryType type, Money amount, DateTime at)
    {
        if (amount.Amount <= 0) throw new DomainException("Valor deve ser positivo.");
        Balance += amount;
        _entries.Add(new WalletEntry(type, amount, at));
    }
}
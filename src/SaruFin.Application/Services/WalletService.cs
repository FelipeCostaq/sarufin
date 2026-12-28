using SaruFin.Application.DTOs;
using SaruFin.Application.Interfaces;
using SaruFin.Domain.Entities;
using SaruFin.Domain.Enums;
using SaruFin.Domain.Exceptions;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Application.Services;

public class WalletService(IWalletRepository wallets, IAssetRepository assets, IQuoteProvider quotes, IMarketCalendar market, TimeProvider clock)
{
    public async Task DepositAsync(Guid userId, DepositRequest request, CancellationToken ct)
    {
        var wallet = await GetOrCreateAsync(userId, ct);
        
        wallet.Deposit(new Money(request.Amount), Now);

        await wallets.SaveChangesAsync(ct);
    }

    public async Task TradeAtMarketAsync(Guid userId, MarketTradeRequest request, CancellationToken ct)
    {
        var asset = await GetAssetAsync(request.Ticker, ct) ?? throw new DomainException("Ação Indisponível.");
        var quote = await quotes.GetQuoteAsync(asset.Ticker, ct) ?? throw new DomainException("Cotação indisponível.");
        var wallet = await GetOrCreateAsync(userId, ct);
        var now = Now;
    }

    public async Task TradeManuallyAsync(Guid userId, ManualTradeRequest request, CancellationToken ct)
    {
        var asset = await GetAssetAsync(request.Ticker, ct) ?? throw new DomainException("Ação Indisponível.");
        var wallet = await GetOrCreateAsync(userId, ct);
        var now = Now;

        wallet.ExecuteTrade(asset, request.Side, TradeSource.Manual, request.Quantity, new Money(request.UnitPrice),
            request.ExecutedAt.ToUniversalTime(), now, market.IsOpen(now));

        await wallets.SaveChangesAsync(ct);
    }

    private DateTime Now => clock.GetUtcNow().UtcDateTime;

    private async Task<Asset?> GetAssetAsync(string ticker, CancellationToken ct) =>
        await assets.GetByTickerAsync(ticker.Trim().ToUpperInvariant(), ct);

    private async Task<Wallet> GetOrCreateAsync(Guid userId, CancellationToken ct)
    {
        var wallet = await wallets.GetByUserIdAsync(userId, ct);

        if (wallet is null)
        {
            wallet = new Wallet(userId);
            wallets.Add(wallet);
        }

        return wallet;
    }

}
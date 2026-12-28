using SaruFin.Domain.Entities;
using SaruFin.Domain.Enums;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Domain.Tests;

public class WalletTests
{
    [Fact]
    public void Compra_desconta_apenas_as_cotas_inteiras()
    {
        var now = DateTime.UtcNow;
        var wallet = new Wallet(Guid.CreateVersion7());
        var asset = new Asset("MXRF11", "Maxi Renda", AssetType.Fii);
        wallet.Deposit(new Money(100m), now);

        wallet.ExecuteTrade(asset, TradeSide.Buy, TradeSource.Market, 11, new Money(8.80m), now, now, true);

        Assert.Equal(3.20m, wallet.Balance.Amount);
        Assert.Equal(11, wallet.GetPosition(asset.Id).Quantity);
    }
}
using SaruFin.Application.DTOs;
using SaruFin.Application.Interfaces;
using SaruFin.Domain.Exceptions;
using SaruFin.Domain.Services;
using SaruFin.Domain.ValueObjects;

namespace SaruFin.Application.Services;

public class FixedIncomeService(IWalletRepository wallets, IFixedIncomeProductRepository products,
    ICdiProvider cdi, TimeProvider clock)
{
    public async Task InvestAsync(Guid userId, InvestRequest request, CancellationToken ct)
    {
        var product = await products.GetByIdAsync(request.ProductId, ct) ?? throw new DomainException("Produto não encontrado.");
        
        var wallet = await wallets.GetByUserIdAsync(userId, ct) ?? throw new DomainException("Saldo insuficiente.");

        wallet.Invest(product, new Money(request.Amount), clock.GetUtcNow().UtcDateTime);
        await wallets.SaveChangesAsync(ct);
    }

    public async Task RedeemAsync(Guid userId, Guid investmentId, CancellationToken ct)
    {
        var wallet = await wallets.GetByUserIdAsync(userId, ct);
        
        var investment = wallet?.Investments.SingleOrDefault(i => i.Id == investmentId) ?? throw new DomainException("Aplicação não encontrada.");

        var now = clock.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);

        var end = today < investment.MaturityDate ? today : investment.MaturityDate;

        var rates = await cdi.GetDailyRatesAsync(investment.StartDate, end, ct);
        
        var value = FixedIncomeCalculator.GrossValue(
            investment.Amount, investment.RateType, investment.Rate, rates);

        var net = TaxCalculator.NetValue(investment.Kind, investment.Amount, value, investment.StartDate, today);

        wallet!.Redeem(investmentId, net, now);
        await wallets.SaveChangesAsync(ct);
    }
}
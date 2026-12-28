using SaruFin.Domain.Enums;

namespace SaruFin.Application.DTOs;

public record MarketTradeRequest(string Ticker, TradeSide Side, int Quantity);
using SaruFin.Domain.Enums;

namespace SaruFin.Application.DTOs;

public record ManualTradeRequest(string Ticker, TradeSide Side, int Quantity, decimal UnitPrice, DateTime ExecutedAt);
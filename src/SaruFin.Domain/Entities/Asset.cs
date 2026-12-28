using SaruFin.Domain.Enums;
using SaruFin.Domain.Exceptions;

namespace SaruFin.Domain.Entities;

public class Asset : Entity
{
    public string Ticker { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public AssetType Type { get; private set; } 
    
    private Asset() { }

    public Asset(string ticker, string name, AssetType type)
    {
        if (string.IsNullOrWhiteSpace(ticker)) throw new DomainException("Ticker obrigatório");

        Ticker = ticker.Trim().ToUpperInvariant();
        Name = name;
        Type = type;
    }
}
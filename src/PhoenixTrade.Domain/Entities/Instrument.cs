namespace PhoenixTrade.Domain.Entities;

public class Instrument
{
    public Guid Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public InstrumentType Type { get; set; }
    public decimal TickSize { get; set; }
    public decimal LotSize { get; set; }
    public InstrumentStatus Status { get; set; }
    
    // Navigation properties
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
    public ICollection<RiskLimit> RiskLimits { get; set; } = new List<RiskLimit>();
}

public enum InstrumentType
{
    Equity,
    Fx,
    Crypto,
    Derivative
}

public enum InstrumentStatus
{
    Active,
    Inactive
}


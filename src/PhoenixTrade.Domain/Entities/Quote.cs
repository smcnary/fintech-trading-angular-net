namespace PhoenixTrade.Domain.Entities;

public class Quote
{
    public Guid Id { get; set; }
    public Guid InstrumentId { get; set; }
    public decimal BidPrice { get; set; }
    public decimal BidSize { get; set; }
    public decimal AskPrice { get; set; }
    public decimal AskSize { get; set; }
    public decimal? LastTradePrice { get; set; }
    public DateTime LastUpdate { get; set; }
    
    // Navigation properties
    public Instrument Instrument { get; set; } = null!;
}

